namespace NardiTech.TradeVerify.Application.Messaging;

public sealed record TradeBookedEvent(
    Guid EventId,
    Guid TradeId,
    string TradeReference,
    string ProductType,
    DateTimeOffset OccurredAt);

public sealed record ConfirmationReceivedEvent(
    Guid EventId,
    Guid ConfirmationId,
    string ConfirmationReference,
    string TradeReference,
    DateTimeOffset OccurredAt);

public sealed record BreakDetectedEvent(
    Guid EventId,
    Guid TradeId,
    string TradeReference,
    Guid MatchResultId,
    Guid? ConfirmationId,
    IReadOnlyList<string> Fields,
    DateTimeOffset OccurredAt);

public sealed record PublishedTradeEvent(
    string EventType,
    Guid EventId,
    string TradeReference,
    DateTimeOffset OccurredAt);
