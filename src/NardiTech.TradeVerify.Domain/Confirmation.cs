namespace NardiTech.TradeVerify.Domain;

public sealed class Confirmation
{
    private Confirmation()
    {
    }

    public Guid Id { get; private set; }

    public string ConfirmationReference { get; private set; } = "";

    public string TradeReference { get; private set; } = "";

    public TradeEconomics Economics { get; private set; } = null!;

    public DateTimeOffset ReceivedAt { get; private set; }

    public static Confirmation Receive(
        string confirmationReference,
        string tradeReference,
        TradeEconomics economics,
        DateTimeOffset receivedAt)
    {
        ArgumentNullException.ThrowIfNull(economics);
        return new Confirmation
        {
            Id = Guid.NewGuid(),
            ConfirmationReference = TradeReferenceRules.Normalize(confirmationReference),
            TradeReference = TradeReferenceRules.Normalize(tradeReference),
            Economics = economics,
            ReceivedAt = receivedAt
        };
    }
}
