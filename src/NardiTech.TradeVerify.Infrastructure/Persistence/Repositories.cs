using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Exceptions;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Infrastructure.Persistence;

internal sealed class TradeRepository : ITradeRepository
{
    private readonly TradeVerifyDbContext _db;

    public TradeRepository(TradeVerifyDbContext db) => _db = db;

    public Task AddAsync(Trade trade, CancellationToken cancellationToken) =>
        _db.Trades.AddAsync(trade, cancellationToken).AsTask();

    public Task<Trade?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _db.Trades.FirstOrDefaultAsync(trade => trade.Id == id, cancellationToken);

    public Task<Trade?> GetByReferenceAsync(string tradeReference, CancellationToken cancellationToken)
    {
        var normalized = tradeReference.Trim().ToUpperInvariant();
        return _db.Trades.FirstOrDefaultAsync(trade => trade.TradeReference == normalized, cancellationToken);
    }

    public async Task<IReadOnlyList<Trade>> ListAsync(CancellationToken cancellationToken) =>
        await _db.Trades.OrderByDescending(trade => trade.BookedAt).ThenBy(trade => trade.TradeReference).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Trade>> ListMatchableAsync(CancellationToken cancellationToken)
    {
        var matchable = new[] { TradeStatus.Booked, TradeStatus.PendingMatch, TradeStatus.Break };
        return await _db.Trades
            .Where(trade => matchable.Contains(trade.Status))
            .OrderBy(trade => trade.BookedAt)
            .ToListAsync(cancellationToken);
    }
}

internal sealed class ConfirmationRepository : IConfirmationRepository
{
    private readonly TradeVerifyDbContext _db;

    public ConfirmationRepository(TradeVerifyDbContext db) => _db = db;

    public Task AddAsync(Confirmation confirmation, CancellationToken cancellationToken) =>
        _db.Confirmations.AddAsync(confirmation, cancellationToken).AsTask();

    public Task<Confirmation?> GetByReferenceAsync(string confirmationReference, CancellationToken cancellationToken)
    {
        var normalized = confirmationReference.Trim().ToUpperInvariant();
        return _db.Confirmations.FirstOrDefaultAsync(
            confirmation => confirmation.ConfirmationReference == normalized,
            cancellationToken);
    }

    public Task<Confirmation?> FindLatestByTradeReferenceAsync(string tradeReference, CancellationToken cancellationToken)
    {
        var normalized = tradeReference.Trim().ToUpperInvariant();
        return _db.Confirmations
            .Where(confirmation => confirmation.TradeReference == normalized)
            .OrderByDescending(confirmation => confirmation.ReceivedAt)
            .ThenByDescending(confirmation => confirmation.ConfirmationReference)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Confirmation>> ListAsync(CancellationToken cancellationToken) =>
        await _db.Confirmations.OrderByDescending(confirmation => confirmation.ReceivedAt).ToListAsync(cancellationToken);
}

internal sealed class ReconciliationStore : IReconciliationStore
{
    private readonly TradeVerifyDbContext _db;

    public ReconciliationStore(TradeVerifyDbContext db) => _db = db;

    public Task AddMatchAsync(MatchResult match, CancellationToken cancellationToken) =>
        _db.MatchResults.AddAsync(match, cancellationToken).AsTask();

    public async Task AddBreaksAsync(IReadOnlyList<BreakItem> breaks, CancellationToken cancellationToken)
    {
        await _db.Breaks.AddRangeAsync(breaks, cancellationToken);
    }

    public async Task<IReadOnlyList<BreakItem>> ListOpenBreaksForTradeAsync(Guid tradeId, CancellationToken cancellationToken) =>
        await _db.Breaks
            .Where(item => item.TradeId == tradeId && item.Status == BreakStatus.Open)
            .ToListAsync(cancellationToken);

    public Task<BreakItem?> GetBreakAsync(Guid id, CancellationToken cancellationToken) =>
        _db.Breaks.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
}

internal sealed class UnitOfWork : IUnitOfWork
{
    private const int DuplicateKeyInIndex = 2601;
    private const int DuplicateKeyInConstraint = 2627;

    private readonly TradeVerifyDbContext _db;

    public UnitOfWork(TradeVerifyDbContext db) => _db = db;

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Forget the stale rows so that a retry in this scope reads them again.
            _db.ChangeTracker.Clear();
            throw new ConcurrentUpdateException();
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: DuplicateKeyInIndex or DuplicateKeyInConstraint })
        {
            _db.ChangeTracker.Clear();
            throw new ConflictException("A record with this reference already exists.");
        }
    }
}

internal sealed class ReconciliationReadStore : IReconciliationReadStore
{
    private readonly TradeVerifyDbContext _db;

    public ReconciliationReadStore(TradeVerifyDbContext db) => _db = db;

    public async Task<ReconciliationSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        var rows = await _db.Trades
            .AsNoTracking()
            .Select(trade => new { trade.Status, Product = trade.Economics.ProductType })
            .ToListAsync(cancellationToken);

        var byStatus = rows
            .GroupBy(row => row.Status)
            .Select(group => new StatusCount(group.Key, group.Count()))
            .ToArray();

        var byProduct = rows
            .GroupBy(row => row.Product)
            .Select(group => new ProductSnapshot(
                group.Key,
                group.Count(),
                group.Count(row => row.Status == TradeStatus.Matched),
                group.Count(row => row.Status == TradeStatus.Break)))
            .OrderBy(group => group.ProductType.ToString())
            .ToArray();

        var openBreaks = await _db.Breaks.CountAsync(item => item.Status == BreakStatus.Open, cancellationToken);
        return new ReconciliationSnapshot(byStatus, openBreaks, byProduct);
    }

    public async Task<IReadOnlyList<BreakDto>> ListBreaksAsync(BreakStatus? status, CancellationToken cancellationToken)
    {
        var query = _db.Breaks.AsNoTracking().AsQueryable();
        if (status is { } selected)
        {
            query = query.Where(item => item.Status == selected);
        }

        var rows = await (
            from item in query
            join trade in _db.Trades.AsNoTracking() on item.TradeId equals trade.Id
            orderby item.DetectedAt descending
            select new { item, trade.TradeReference }).ToListAsync(cancellationToken);

        return rows.Select(row => new BreakDto(
            row.item.Id,
            row.item.TradeId,
            row.TradeReference,
            row.item.MatchResultId,
            row.item.ConfirmationId,
            row.item.Field.ToString(),
            row.item.BookedValue,
            row.item.ConfirmedValue,
            row.item.Status.ToString(),
            row.item.DetectedAt,
            row.item.ResolvedAt)).ToArray();
    }

    public async Task<BreakDto?> GetBreakAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await (
            from item in _db.Breaks.AsNoTracking()
            join trade in _db.Trades.AsNoTracking() on item.TradeId equals trade.Id
            where item.Id == id
            select new { item, trade.TradeReference }).FirstOrDefaultAsync(cancellationToken);

        if (row is null)
        {
            return null;
        }

        return new BreakDto(
            row.item.Id,
            row.item.TradeId,
            row.TradeReference,
            row.item.MatchResultId,
            row.item.ConfirmationId,
            row.item.Field.ToString(),
            row.item.BookedValue,
            row.item.ConfirmedValue,
            row.item.Status.ToString(),
            row.item.DetectedAt,
            row.item.ResolvedAt);
    }

    public async Task<IReadOnlyList<MatchDto>> ListMatchesAsync(int take, CancellationToken cancellationToken)
    {
        var bounded = Math.Clamp(take, 1, 500);
        var rows = await (
            from match in _db.MatchResults.AsNoTracking()
            join trade in _db.Trades.AsNoTracking() on match.TradeId equals trade.Id
            orderby match.ComparedAt descending
            select new
            {
                match,
                trade.TradeReference,
                ConfirmationReference = _db.Confirmations
                    .Where(confirmation => confirmation.Id == match.ConfirmationId)
                    .Select(confirmation => confirmation.ConfirmationReference)
                    .FirstOrDefault()
            }).Take(bounded).ToListAsync(cancellationToken);

        return rows.Select(row => new MatchDto(
            row.match.Id,
            row.match.TradeId,
            row.TradeReference,
            row.match.ConfirmationId,
            row.ConfirmationReference,
            row.match.Outcome.ToString(),
            row.match.ComparedAt,
            row.match.PriceAbsoluteTolerance,
            row.match.NotionalAbsoluteTolerance,
            row.match.NotionalRelativeTolerance,
            row.match.TradeDateToleranceDays,
            row.match.ValueDateToleranceDays,
            row.match.MaturityDateToleranceDays)).ToArray();
    }
}
