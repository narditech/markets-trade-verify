using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Messaging;

namespace NardiTech.TradeVerify.Infrastructure.Messaging;

public sealed class ServiceBusTradeEventPublisher : ITradeEventPublisher, IAsyncDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ServiceBusClient _client;
    private readonly ServiceBusSender _tradeBooked;
    private readonly ServiceBusSender _confirmationReceived;
    private readonly ServiceBusSender _breakDetected;
    private readonly ILogger<ServiceBusTradeEventPublisher> _logger;

    public ServiceBusTradeEventPublisher(IOptions<MessagingOptions> options, ILogger<ServiceBusTradeEventPublisher> logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        var value = options.Value;
        if (string.IsNullOrWhiteSpace(value.ConnectionString))
        {
            throw new InvalidOperationException("Messaging:ConnectionString is required when Messaging:Provider is ServiceBus.");
        }

        _client = new ServiceBusClient(value.ConnectionString);
        _tradeBooked = _client.CreateSender(value.TradeBookedQueue);
        _confirmationReceived = _client.CreateSender(value.ConfirmationReceivedQueue);
        _breakDetected = _client.CreateSender(value.BreakDetectedQueue);
        _logger = logger;
    }

    public Task PublishTradeBookedAsync(TradeBookedEvent tradeBooked, CancellationToken cancellationToken) =>
        SendAsync(_tradeBooked, "trade-booked", tradeBooked.EventId, tradeBooked, cancellationToken);

    public Task PublishConfirmationReceivedAsync(ConfirmationReceivedEvent confirmationReceived, CancellationToken cancellationToken) =>
        SendAsync(_confirmationReceived, "confirmation-received", confirmationReceived.EventId, confirmationReceived, cancellationToken);

    public Task PublishBreakDetectedAsync(BreakDetectedEvent breakDetected, CancellationToken cancellationToken) =>
        SendAsync(_breakDetected, "break-detected", breakDetected.EventId, breakDetected, cancellationToken);

    public async ValueTask DisposeAsync()
    {
        await _tradeBooked.DisposeAsync();
        await _confirmationReceived.DisposeAsync();
        await _breakDetected.DisposeAsync();
        await _client.DisposeAsync();
    }

    private async Task SendAsync<T>(ServiceBusSender sender, string subject, Guid eventId, T payload, CancellationToken cancellationToken)
    {
        var message = new ServiceBusMessage(BinaryData.FromObjectAsJson(payload, JsonOptions))
        {
            ContentType = "application/json",
            Subject = subject,
            MessageId = eventId.ToString()
        };
        await sender.SendMessageAsync(message, cancellationToken);
        _logger.LogInformation("Published {Subject} {EventId}", subject, eventId);
    }
}
