namespace NardiTech.TradeVerify.Domain;

public sealed class BreakItem
{
    private BreakItem()
    {
    }

    public Guid Id { get; private set; }

    public Guid TradeId { get; private set; }

    public Guid MatchResultId { get; private set; }

    public Guid? ConfirmationId { get; private set; }

    public BreakField Field { get; private set; }

    public string BookedValue { get; private set; } = "";

    public string ConfirmedValue { get; private set; } = "";

    public BreakStatus Status { get; private set; }

    public DateTimeOffset DetectedAt { get; private set; }

    public DateTimeOffset? ResolvedAt { get; private set; }

    public static BreakItem Open(
        Guid tradeId,
        Guid matchResultId,
        Guid? confirmationId,
        FieldMismatch mismatch,
        DateTimeOffset detectedAt)
    {
        ArgumentNullException.ThrowIfNull(mismatch);
        return new BreakItem
        {
            Id = Guid.NewGuid(),
            TradeId = tradeId,
            MatchResultId = matchResultId,
            ConfirmationId = confirmationId,
            Field = mismatch.Field,
            BookedValue = mismatch.BookedValue,
            ConfirmedValue = mismatch.ConfirmedValue,
            Status = BreakStatus.Open,
            DetectedAt = detectedAt
        };
    }

    public void Resolve(DateTimeOffset now)
    {
        if (Status != BreakStatus.Open)
        {
            throw new DomainException($"Only an open break can be resolved. Current status is {Status}.");
        }

        Status = BreakStatus.Resolved;
        ResolvedAt = now;
    }

    public void Supersede(DateTimeOffset now)
    {
        if (Status != BreakStatus.Open)
        {
            throw new DomainException($"Only an open break can be superseded. Current status is {Status}.");
        }

        Status = BreakStatus.Superseded;
        ResolvedAt = now;
    }
}
