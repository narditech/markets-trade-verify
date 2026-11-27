using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Exceptions;
using NardiTech.TradeVerify.Application.Mapping;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Reconciliation;

public interface IReconciliationQueryService
{
    Task<IReadOnlyList<TradeDto>> ListTradesAsync(CancellationToken cancellationToken);

    Task<TradeDto> GetTradeAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ConfirmationDto>> ListConfirmationsAsync(CancellationToken cancellationToken);

    Task<ReconciliationReportDto> GetReportAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<BreakDto>> ListBreaksAsync(BreakStatus? status, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchDto>> ListMatchesAsync(int take, CancellationToken cancellationToken);
}

public sealed class ReconciliationQueryService : IReconciliationQueryService
{
    private readonly ITradeRepository _trades;
    private readonly IConfirmationRepository _confirmations;
    private readonly IReconciliationReadStore _read;
    private readonly TimeProvider _time;

    public ReconciliationQueryService(
        ITradeRepository trades,
        IConfirmationRepository confirmations,
        IReconciliationReadStore read,
        TimeProvider time)
    {
        _trades = trades;
        _confirmations = confirmations;
        _read = read;
        _time = time;
    }

    public async Task<IReadOnlyList<TradeDto>> ListTradesAsync(CancellationToken cancellationToken)
    {
        var trades = await _trades.ListAsync(cancellationToken);
        return trades.Select(TradeMap.ToDto).ToArray();
    }

    public async Task<TradeDto> GetTradeAsync(Guid id, CancellationToken cancellationToken)
    {
        var trade = await _trades.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Trade {id} was not found.");
        return TradeMap.ToDto(trade);
    }

    public async Task<IReadOnlyList<ConfirmationDto>> ListConfirmationsAsync(CancellationToken cancellationToken)
    {
        var confirmations = await _confirmations.ListAsync(cancellationToken);
        return confirmations.Select(TradeMap.ToDto).ToArray();
    }

    public async Task<ReconciliationReportDto> GetReportAsync(CancellationToken cancellationToken)
    {
        var snapshot = await _read.GetSnapshotAsync(cancellationToken);
        var booked = Count(snapshot, TradeStatus.Booked);
        var pending = Count(snapshot, TradeStatus.PendingMatch);
        var matched = Count(snapshot, TradeStatus.Matched);
        var breaks = Count(snapshot, TradeStatus.Break);
        var cancelled = Count(snapshot, TradeStatus.Cancelled);
        var settled = Count(snapshot, TradeStatus.Settled);
        var byProduct = snapshot.ByProduct
            .Select(product => new ProductBreakdownDto(product.ProductType.ToString(), product.Trades, product.Matched, product.Breaks))
            .ToArray();

        return new ReconciliationReportDto(
            _time.GetUtcNow(),
            booked + pending + matched + breaks + cancelled + settled,
            booked,
            pending,
            matched,
            breaks,
            cancelled,
            settled,
            booked + pending,
            snapshot.OpenBreaks,
            byProduct);
    }

    public Task<IReadOnlyList<BreakDto>> ListBreaksAsync(BreakStatus? status, CancellationToken cancellationToken) =>
        _read.ListBreaksAsync(status, cancellationToken);

    public Task<IReadOnlyList<MatchDto>> ListMatchesAsync(int take, CancellationToken cancellationToken) =>
        _read.ListMatchesAsync(take, cancellationToken);

    private static int Count(ReconciliationSnapshot snapshot, TradeStatus status) =>
        snapshot.ByStatus.FirstOrDefault(row => row.Status == status)?.Count ?? 0;
}
