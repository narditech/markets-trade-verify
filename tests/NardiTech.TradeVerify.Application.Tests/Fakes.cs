using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Messaging;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Tests;

internal sealed class FixedTimeProvider : TimeProvider
{
    public FixedTimeProvider(DateTimeOffset utcNow) => UtcNow = utcNow;

    public DateTimeOffset UtcNow { get; }

    public override DateTimeOffset GetUtcNow() => UtcNow;
}

internal sealed class InMemoryTrades : ITradeRepository
{
    private readonly List<Trade> _trades = [];

    public IReadOnlyList<Trade> All => _trades;

    public Task AddAsync(Trade trade, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _trades.Add(trade);
        return Task.CompletedTask;
    }

    public Task<Trade?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_trades.FirstOrDefault(trade => trade.Id == id));
    }

    public Task<Trade?> GetByReferenceAsync(string tradeReference, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalized = tradeReference.Trim().ToUpperInvariant();
        return Task.FromResult(_trades.FirstOrDefault(trade => trade.TradeReference == normalized));
    }

    public Task<IReadOnlyList<Trade>> ListAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<Trade>>(_trades.ToArray());
    }

    public Task<IReadOnlyList<Trade>> ListMatchableAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<Trade> rows = _trades
            .Where(trade => trade.Status is TradeStatus.Booked or TradeStatus.PendingMatch or TradeStatus.Break)
            .ToArray();
        return Task.FromResult(rows);
    }
}

internal sealed class InMemoryConfirmations : IConfirmationRepository
{
    private readonly List<Confirmation> _confirmations = [];

    public Task AddAsync(Confirmation confirmation, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _confirmations.Add(confirmation);
        return Task.CompletedTask;
    }

    public Task<Confirmation?> GetByReferenceAsync(string confirmationReference, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalized = confirmationReference.Trim().ToUpperInvariant();
        return Task.FromResult(_confirmations.FirstOrDefault(confirmation => confirmation.ConfirmationReference == normalized));
    }

    public Task<Confirmation?> FindLatestByTradeReferenceAsync(string tradeReference, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalized = tradeReference.Trim().ToUpperInvariant();
        return Task.FromResult(_confirmations
            .Where(confirmation => confirmation.TradeReference == normalized)
            .OrderByDescending(confirmation => confirmation.ReceivedAt)
            .FirstOrDefault());
    }

    public Task<IReadOnlyList<Confirmation>> ListAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<Confirmation>>(_confirmations.ToArray());
    }
}

internal sealed class InMemoryReconciliation : IReconciliationStore
{
    public List<MatchResult> Matches { get; } = [];

    public List<BreakItem> Breaks { get; } = [];

    public Task AddMatchAsync(MatchResult match, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Matches.Add(match);
        return Task.CompletedTask;
    }

    public Task AddBreaksAsync(IReadOnlyList<BreakItem> breaks, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Breaks.AddRange(breaks);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<BreakItem>> ListOpenBreaksForTradeAsync(Guid tradeId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<BreakItem> rows = Breaks.Where(item => item.TradeId == tradeId && item.Status == BreakStatus.Open).ToArray();
        return Task.FromResult(rows);
    }

    public Task<BreakItem?> GetBreakAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Breaks.FirstOrDefault(item => item.Id == id));
    }
}

internal sealed class CountingUnitOfWork : IUnitOfWork
{
    public int Saves { get; private set; }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Saves++;
        return Task.CompletedTask;
    }
}

internal sealed class SpyPublisher : ITradeEventPublisher
{
    public List<string> Events { get; } = [];

    public Task PublishTradeBookedAsync(TradeBookedEvent tradeBooked, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Events.Add("trade-booked");
        return Task.CompletedTask;
    }

    public Task PublishConfirmationReceivedAsync(ConfirmationReceivedEvent confirmationReceived, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Events.Add("confirmation-received");
        return Task.CompletedTask;
    }

    public Task PublishBreakDetectedAsync(BreakDetectedEvent breakDetected, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Events.Add("break-detected:" + string.Join(',', breakDetected.Fields));
        return Task.CompletedTask;
    }
}
