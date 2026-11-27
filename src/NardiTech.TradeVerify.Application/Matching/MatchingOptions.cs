using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Matching;

public sealed class MatchingOptions
{
    public const string SectionName = "Matching";

    public decimal PriceAbsoluteTolerance { get; set; } = 0.0001m;

    public decimal NotionalAbsoluteTolerance { get; set; } = 1.00m;

    public decimal NotionalRelativeTolerance { get; set; }

    public int TradeDateToleranceDays { get; set; }

    public int ValueDateToleranceDays { get; set; }

    public int MaturityDateToleranceDays { get; set; }

    public MatchTolerances ToTolerances() => new(
        PriceAbsoluteTolerance,
        NotionalAbsoluteTolerance,
        NotionalRelativeTolerance,
        TradeDateToleranceDays,
        ValueDateToleranceDays,
        MaturityDateToleranceDays);
}
