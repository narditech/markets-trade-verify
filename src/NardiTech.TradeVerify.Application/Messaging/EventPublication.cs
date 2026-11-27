using Microsoft.Extensions.Logging;

namespace NardiTech.TradeVerify.Application.Messaging;

internal static class EventPublication
{
    public static async Task PublishAsync(Func<Task> publish, ILogger logger, string eventType, string tradeReference)
    {
        try
        {
            await publish();
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Failed to publish {EventType} for {TradeReference}. The database change was kept. Delivery is best-effort and this lab has no transactional outbox.",
                eventType,
                tradeReference);
        }
    }
}
