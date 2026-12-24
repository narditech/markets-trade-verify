using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Exceptions;
using NardiTech.TradeVerify.Application.Matching;
using NardiTech.TradeVerify.Application.Messaging;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Reconciliation;

public interface IMatchingService
{
    Task<MatchRunDto> MatchTradeAsync(Guid tradeId, CancellationToken cancellationToken);

    Task<MatchAllResultDto> MatchOpenTradesAsync(CancellationToken cancellationToken);
}

public sealed class MatchingService : IMatchingService
{
    private const int MaxAttempts = 5;

    private readonly ITradeRepository _trades;
    private readonly IConfirmationRepository _confirmations;
    private readonly IReconciliationStore _store;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITradeEventPublisher _publisher;
    private readonly IOptions<MatchingOptions> _matchingOptions;
    private readonly TimeProvider _time;
    private readonly ILogger<MatchingService> _logger;

    public MatchingService(
        ITradeRepository trades,
        IConfirmationRepository confirmations,
        IReconciliationStore store,
        IUnitOfWork unitOfWork,
        ITradeEventPublisher publisher,
        IOptions<MatchingOptions> matchingOptions,
        TimeProvider time,
        ILogger<MatchingService> logger)
    {
        _trades = trades;
        _confirmations = confirmations;
        _store = store;
        _unitOfWork = unitOfWork;
        _publisher = publisher;
        _matchingOptions = matchingOptions;
        _time = time;
        _logger = logger;
    }

    public async Task<MatchAllResultDto> MatchOpenTradesAsync(CancellationToken cancellationToken)
    {
        var trades = await _trades.ListMatchableAsync(cancellationToken);
        var matched = 0;
        var breaks = 0;
        var unmatched = 0;
        var closed = 0;
        foreach (var trade in trades)
        {
            var (_, result) = await TryMatchAsync(trade.Id, cancellationToken);
            if (result is null)
            {
                // Settled or cancelled since the list was read.
                closed++;
                continue;
            }

            switch (result.Outcome)
            {
                case nameof(MatchOutcome.Matched):
                    matched++;
                    break;
                case nameof(MatchOutcome.Break):
                    breaks++;
                    break;
                default:
                    unmatched++;
                    break;
            }
        }

        _logger.LogInformation(
            "Match run considered {Considered} trades: {Matched} matched, {Breaks} breaks, {Unmatched} unmatched",
            trades.Count - closed,
            matched,
            breaks,
            unmatched);

        return new MatchAllResultDto(trades.Count - closed, matched, breaks, unmatched);
    }

    public async Task<MatchRunDto> MatchTradeAsync(Guid tradeId, CancellationToken cancellationToken)
    {
        var (status, result) = await TryMatchAsync(tradeId, cancellationToken);
        return result ?? throw new DomainException($"Cannot match a trade in status {status}.");
    }

    private async Task<(TradeStatus Status, MatchRunDto? Result)> TryMatchAsync(Guid tradeId, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await MatchOnceAsync(tradeId, cancellationToken);
            }
            catch (ConcurrentUpdateException) when (attempt < MaxAttempts)
            {
                _logger.LogInformation("Trade {TradeId} changed while it was being matched; attempt {Attempt}", tradeId, attempt);
            }
        }
    }

    private async Task<(TradeStatus Status, MatchRunDto? Result)> MatchOnceAsync(Guid tradeId, CancellationToken cancellationToken)
    {
        var trade = await _trades.GetByIdAsync(tradeId, cancellationToken)
            ?? throw new NotFoundException($"Trade {tradeId} was not found.");
        if (trade.Status is TradeStatus.Cancelled or TradeStatus.Settled)
        {
            return (trade.Status, null);
        }

        var confirmation = await _confirmations.FindLatestByTradeReferenceAsync(trade.TradeReference, cancellationToken);
        var tolerances = _matchingOptions.Value.ToTolerances();
        var evaluation = TradeMatcher.Evaluate(trade.Economics, confirmation?.Economics, tolerances);
        var now = _time.GetUtcNow();

        trade.ApplyMatch(evaluation.Outcome, now);

        var openBreaks = await _store.ListOpenBreaksForTradeAsync(trade.Id, cancellationToken);
        foreach (var openBreak in openBreaks)
        {
            openBreak.Supersede(now);
        }

        var match = MatchResult.Create(trade.Id, confirmation?.Id, evaluation.Outcome, tolerances, now);
        await _store.AddMatchAsync(match, cancellationToken);

        if (evaluation.Outcome == MatchOutcome.Break)
        {
            var breaks = evaluation.Mismatches
                .Select(mismatch => BreakItem.Open(trade.Id, match.Id, confirmation?.Id, mismatch, now))
                .ToArray();
            await _store.AddBreaksAsync(breaks, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (evaluation.Outcome == MatchOutcome.Break)
        {
            var fields = evaluation.Mismatches.Select(mismatch => mismatch.Field.ToString()).ToArray();
            await EventPublication.PublishAsync(
                () => _publisher.PublishBreakDetectedAsync(
                    new BreakDetectedEvent(
                        Guid.NewGuid(),
                        trade.Id,
                        trade.TradeReference,
                        match.Id,
                        confirmation?.Id,
                        fields,
                        now),
                    cancellationToken),
                _logger,
                "break-detected",
                trade.TradeReference);
        }

        _logger.LogInformation(
            "Matched trade {TradeReference} with outcome {Outcome} and {BreakCount} break fields",
            trade.TradeReference,
            evaluation.Outcome,
            evaluation.Mismatches.Count);

        return (trade.Status, new MatchRunDto(
            trade.Id,
            trade.TradeReference,
            trade.Status.ToString(),
            evaluation.Outcome.ToString(),
            evaluation.Mismatches.Count));
    }
}
