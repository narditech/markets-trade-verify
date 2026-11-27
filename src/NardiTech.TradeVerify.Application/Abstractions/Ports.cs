using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Messaging;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Abstractions;

public interface ITradeRepository
{
    Task AddAsync(Trade trade, CancellationToken cancellationToken);

    Task<Trade?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Trade?> GetByReferenceAsync(string tradeReference, CancellationToken cancellationToken);

    Task<IReadOnlyList<Trade>> ListAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Trade>> ListMatchableAsync(CancellationToken cancellationToken);
}

public interface IConfirmationRepository
{
    Task AddAsync(Confirmation confirmation, CancellationToken cancellationToken);

    Task<Confirmation?> GetByReferenceAsync(string confirmationReference, CancellationToken cancellationToken);

    Task<Confirmation?> FindLatestByTradeReferenceAsync(string tradeReference, CancellationToken cancellationToken);

    Task<IReadOnlyList<Confirmation>> ListAsync(CancellationToken cancellationToken);
}

public interface IReconciliationStore
{
    Task AddMatchAsync(MatchResult match, CancellationToken cancellationToken);

    Task AddBreaksAsync(IReadOnlyList<BreakItem> breaks, CancellationToken cancellationToken);

    Task<IReadOnlyList<BreakItem>> ListOpenBreaksForTradeAsync(Guid tradeId, CancellationToken cancellationToken);

    Task<BreakItem?> GetBreakAsync(Guid id, CancellationToken cancellationToken);
}

public interface IReconciliationReadStore
{
    Task<ReconciliationSnapshot> GetSnapshotAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<BreakDto>> ListBreaksAsync(BreakStatus? status, CancellationToken cancellationToken);

    Task<BreakDto?> GetBreakAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchDto>> ListMatchesAsync(int take, CancellationToken cancellationToken);
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public interface ITradeEventPublisher
{
    Task PublishTradeBookedAsync(TradeBookedEvent tradeBooked, CancellationToken cancellationToken);

    Task PublishConfirmationReceivedAsync(ConfirmationReceivedEvent confirmationReceived, CancellationToken cancellationToken);

    Task PublishBreakDetectedAsync(BreakDetectedEvent breakDetected, CancellationToken cancellationToken);
}

public interface IPublishedTradeEventLog
{
    IReadOnlyList<PublishedTradeEvent> Events { get; }
}
