namespace NardiTech.TradeVerify.Application.Contracts;

public sealed record BookTradeCommand(
    string TradeReference,
    Domain.ProductType ProductType,
    Domain.TradeDirection Direction,
    string CounterpartyName,
    string Underlying,
    decimal Notional,
    string Currency,
    decimal Price,
    DateOnly TradeDate,
    DateOnly ValueDate,
    DateOnly? MaturityDate);

public sealed record ReceiveConfirmationCommand(
    string ConfirmationReference,
    string TradeReference,
    Domain.ProductType ProductType,
    Domain.TradeDirection Direction,
    string CounterpartyName,
    string Underlying,
    decimal Notional,
    string Currency,
    decimal Price,
    DateOnly TradeDate,
    DateOnly ValueDate,
    DateOnly? MaturityDate);

public sealed record TradeDto(
    Guid Id,
    string TradeReference,
    string ProductType,
    string Direction,
    string CounterpartyName,
    string Underlying,
    decimal Notional,
    string Currency,
    decimal Price,
    DateOnly TradeDate,
    DateOnly ValueDate,
    DateOnly? MaturityDate,
    string Status,
    DateTimeOffset BookedAt,
    DateTimeOffset UpdatedAt);

public sealed record ConfirmationDto(
    Guid Id,
    string ConfirmationReference,
    string TradeReference,
    string ProductType,
    string Direction,
    string CounterpartyName,
    string Underlying,
    decimal Notional,
    string Currency,
    decimal Price,
    DateOnly TradeDate,
    DateOnly ValueDate,
    DateOnly? MaturityDate,
    DateTimeOffset ReceivedAt);

public sealed record BreakDto(
    Guid Id,
    Guid TradeId,
    string TradeReference,
    Guid MatchResultId,
    Guid? ConfirmationId,
    string Field,
    string BookedValue,
    string ConfirmedValue,
    string Status,
    DateTimeOffset DetectedAt,
    DateTimeOffset? ResolvedAt);

public sealed record MatchDto(
    Guid Id,
    Guid TradeId,
    string TradeReference,
    Guid? ConfirmationId,
    string? ConfirmationReference,
    string Outcome,
    DateTimeOffset ComparedAt,
    decimal PriceAbsoluteTolerance,
    decimal NotionalAbsoluteTolerance,
    decimal NotionalRelativeTolerance,
    int TradeDateToleranceDays,
    int ValueDateToleranceDays,
    int MaturityDateToleranceDays);

public sealed record MatchRunDto(
    Guid TradeId,
    string TradeReference,
    string Status,
    string Outcome,
    int BreakFieldCount);

public sealed record MatchAllResultDto(int Considered, int Matched, int Breaks, int Unmatched);

public sealed record ProductBreakdownDto(string ProductType, int Trades, int Matched, int Breaks);

public sealed record ReconciliationReportDto(
    DateTimeOffset GeneratedAt,
    int TotalTrades,
    int Booked,
    int PendingMatch,
    int Matched,
    int Breaks,
    int Cancelled,
    int Settled,
    int Unmatched,
    int OpenBreaks,
    IReadOnlyList<ProductBreakdownDto> ByProduct);

public sealed record StatusCount(Domain.TradeStatus Status, int Count);

public sealed record ProductSnapshot(Domain.ProductType ProductType, int Trades, int Matched, int Breaks);

public sealed record ReconciliationSnapshot(
    IReadOnlyList<StatusCount> ByStatus,
    int OpenBreaks,
    IReadOnlyList<ProductSnapshot> ByProduct);
