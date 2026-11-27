using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Messaging;

namespace NardiTech.TradeVerify.Infrastructure.Messaging;

public sealed class InMemoryTradeEventPublisher : ITradeEventPublisher, IPublishedTradeEventLog
{
    private readonly ConcurrentQueue<PublishedTradeEvent> _events = new();
    private readonly ILogger<InMemoryTradeEventPublisher> _logger;

    public InMemoryTradeEventPublisher(ILogger<InMemoryTradeEventPublisher> logger) => _logger = logger;

    public IReadOnlyList<PublishedTradeEvent> Events => _events.ToArray();

    public Task PublishTradeBookedAsync(TradeBookedEvent tradeBooked, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tradeBooked);
        cancellationToken.ThrowIfCancellationRequested();
        _events.Enqueue(new PublishedTradeEvent("trade-booked", tradeBooked.EventId, tradeBooked.TradeReference, tradeBooked.OccurredAt));
        _logger.LogInformation("In-memory trade-booked {TradeReference} {EventId}", tradeBooked.TradeReference, tradeBooked.EventId);
        return Task.CompletedTask;
    }

    public Task PublishConfirmationReceivedAsync(ConfirmationReceivedEvent confirmationReceived, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(confirmationReceived);
        cancellationToken.ThrowIfCancellationRequested();
        _events.Enqueue(new PublishedTradeEvent(
            "confirmation-received",
            confirmationReceived.EventId,
            confirmationReceived.TradeReference,
            confirmationReceived.OccurredAt));
        _logger.LogInformation(
            "In-memory confirmation-received {TradeReference} {EventId}",
            confirmationReceived.TradeReference,
            confirmationReceived.EventId);
        return Task.CompletedTask;
    }

    public Task PublishBreakDetectedAsync(BreakDetectedEvent breakDetected, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(breakDetected);
        cancellationToken.ThrowIfCancellationRequested();
        _events.Enqueue(new PublishedTradeEvent("break-detected", breakDetected.EventId, breakDetected.TradeReference, breakDetected.OccurredAt));
        _logger.LogInformation(
            "In-memory break-detected {TradeReference} {EventId} fields {Fields}",
            breakDetected.TradeReference,
            breakDetected.EventId,
            string.Join(',', breakDetected.Fields));
        return Task.CompletedTask;
    }
}
