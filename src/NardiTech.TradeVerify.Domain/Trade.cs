namespace NardiTech.TradeVerify.Domain;

public sealed class Trade
{
    private Trade()
    {
    }

    public Guid Id { get; private set; }

    public string TradeReference { get; private set; } = "";

    public TradeEconomics Economics { get; private set; } = null!;

    public TradeStatus Status { get; private set; }

    public DateTimeOffset BookedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public static Trade Book(string tradeReference, TradeEconomics economics, DateTimeOffset bookedAt)
    {
        ArgumentNullException.ThrowIfNull(economics);
        return new Trade
        {
            Id = Guid.NewGuid(),
            TradeReference = TradeReferenceRules.Normalize(tradeReference),
            Economics = economics,
            Status = TradeStatus.Booked,
            BookedAt = bookedAt,
            UpdatedAt = bookedAt
        };
    }

    public void ApplyMatch(MatchOutcome outcome, DateTimeOffset now)
    {
        if (Status is TradeStatus.Cancelled or TradeStatus.Settled)
        {
            throw new DomainException($"Cannot match a trade in status {Status}.");
        }

        Status = outcome switch
        {
            MatchOutcome.Matched => TradeStatus.Matched,
            MatchOutcome.Break => TradeStatus.Break,
            MatchOutcome.Unmatched => TradeStatus.PendingMatch,
            _ => throw new DomainException($"Match outcome {outcome} is not recognized.")
        };
        UpdatedAt = now;
    }

    public void Cancel(DateTimeOffset now)
    {
        if (Status is TradeStatus.Cancelled or TradeStatus.Settled)
        {
            throw new DomainException($"Cannot cancel a trade in status {Status}.");
        }

        Status = TradeStatus.Cancelled;
        UpdatedAt = now;
    }

    public void MarkSettled(DateTimeOffset now)
    {
        if (Status != TradeStatus.Matched)
        {
            throw new DomainException("Only a matched trade can be marked settled.");
        }

        Status = TradeStatus.Settled;
        UpdatedAt = now;
    }
}
