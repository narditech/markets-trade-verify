namespace NardiTech.TradeVerify.Domain;

public sealed class MatchTolerances
{
    public MatchTolerances(
        decimal priceAbsoluteTolerance,
        decimal notionalAbsoluteTolerance,
        decimal notionalRelativeTolerance,
        int tradeDateToleranceDays,
        int valueDateToleranceDays,
        int maturityDateToleranceDays)
    {
        if (priceAbsoluteTolerance < 0 || notionalAbsoluteTolerance < 0 || notionalRelativeTolerance < 0)
        {
            throw new DomainException("Tolerances cannot be negative.");
        }

        if (notionalRelativeTolerance > 1)
        {
            throw new DomainException("Relative notional tolerance is a fraction and cannot exceed 1.");
        }

        if (tradeDateToleranceDays < 0 || valueDateToleranceDays < 0 || maturityDateToleranceDays < 0)
        {
            throw new DomainException("Date tolerances cannot be negative.");
        }

        PriceAbsoluteTolerance = priceAbsoluteTolerance;
        NotionalAbsoluteTolerance = notionalAbsoluteTolerance;
        NotionalRelativeTolerance = notionalRelativeTolerance;
        TradeDateToleranceDays = tradeDateToleranceDays;
        ValueDateToleranceDays = valueDateToleranceDays;
        MaturityDateToleranceDays = maturityDateToleranceDays;
    }

    public decimal PriceAbsoluteTolerance { get; }

    public decimal NotionalAbsoluteTolerance { get; }

    public decimal NotionalRelativeTolerance { get; }

    public int TradeDateToleranceDays { get; }

    public int ValueDateToleranceDays { get; }

    public int MaturityDateToleranceDays { get; }

    public static MatchTolerances Default { get; } = new(0.0001m, 1.00m, 0m, 0, 0, 0);
}
