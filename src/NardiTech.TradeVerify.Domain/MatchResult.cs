namespace NardiTech.TradeVerify.Domain;

public sealed class MatchResult
{
    private MatchResult()
    {
    }

    public Guid Id { get; private set; }

    public Guid TradeId { get; private set; }

    public Guid? ConfirmationId { get; private set; }

    public MatchOutcome Outcome { get; private set; }

    public decimal PriceAbsoluteTolerance { get; private set; }

    public decimal NotionalAbsoluteTolerance { get; private set; }

    public decimal NotionalRelativeTolerance { get; private set; }

    public int TradeDateToleranceDays { get; private set; }

    public int ValueDateToleranceDays { get; private set; }

    public int MaturityDateToleranceDays { get; private set; }

    public DateTimeOffset ComparedAt { get; private set; }

    public static MatchResult Create(
        Guid tradeId,
        Guid? confirmationId,
        MatchOutcome outcome,
        MatchTolerances tolerances,
        DateTimeOffset comparedAt)
    {
        ArgumentNullException.ThrowIfNull(tolerances);
        if (!Enum.IsDefined(outcome))
        {
            throw new DomainException($"Match outcome {outcome} is not recognized.");
        }

        return new MatchResult
        {
            Id = Guid.NewGuid(),
            TradeId = tradeId,
            ConfirmationId = confirmationId,
            Outcome = outcome,
            PriceAbsoluteTolerance = tolerances.PriceAbsoluteTolerance,
            NotionalAbsoluteTolerance = tolerances.NotionalAbsoluteTolerance,
            NotionalRelativeTolerance = tolerances.NotionalRelativeTolerance,
            TradeDateToleranceDays = tolerances.TradeDateToleranceDays,
            ValueDateToleranceDays = tolerances.ValueDateToleranceDays,
            MaturityDateToleranceDays = tolerances.MaturityDateToleranceDays,
            ComparedAt = comparedAt
        };
    }
}
