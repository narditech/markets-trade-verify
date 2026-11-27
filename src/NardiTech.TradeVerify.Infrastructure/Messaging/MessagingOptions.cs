namespace NardiTech.TradeVerify.Infrastructure.Messaging;

public sealed class MessagingOptions
{
    public const string SectionName = "Messaging";

    public string Provider { get; set; } = "InMemory";

    public string ConnectionString { get; set; } = "";

    public string TradeBookedQueue { get; set; } = "trade-booked";

    public string ConfirmationReceivedQueue { get; set; } = "confirmation-received";

    public string BreakDetectedQueue { get; set; } = "break-detected";
}
