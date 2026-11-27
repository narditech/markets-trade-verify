using System.Globalization;

namespace NardiTech.TradeVerify.Domain;

public static class TradeMatcher
{
    public static MatchEvaluation Evaluate(TradeEconomics booked, TradeEconomics? confirmed, MatchTolerances tolerances)
    {
        ArgumentNullException.ThrowIfNull(booked);
        ArgumentNullException.ThrowIfNull(tolerances);

        if (confirmed is null)
        {
            return MatchEvaluation.Unmatched();
        }

        var mismatches = new List<FieldMismatch>();

        if (booked.ProductType != confirmed.ProductType)
        {
            mismatches.Add(new FieldMismatch(BreakField.ProductType, booked.ProductType.ToString(), confirmed.ProductType.ToString()));
        }

        if (booked.Direction != confirmed.Direction)
        {
            mismatches.Add(new FieldMismatch(BreakField.Direction, booked.Direction.ToString(), confirmed.Direction.ToString()));
        }

        if (!SameLabel(booked.CounterpartyName, confirmed.CounterpartyName))
        {
            mismatches.Add(new FieldMismatch(BreakField.Counterparty, booked.CounterpartyName, confirmed.CounterpartyName));
        }

        if (!SameLabel(booked.Underlying, confirmed.Underlying))
        {
            mismatches.Add(new FieldMismatch(BreakField.Underlying, booked.Underlying, confirmed.Underlying));
        }

        if (!string.Equals(booked.Currency, confirmed.Currency, StringComparison.OrdinalIgnoreCase))
        {
            mismatches.Add(new FieldMismatch(BreakField.Currency, booked.Currency, confirmed.Currency));
        }

        if (!NotionalWithin(booked.Notional, confirmed.Notional, tolerances))
        {
            mismatches.Add(new FieldMismatch(BreakField.Notional, FormatNotional(booked.Notional), FormatNotional(confirmed.Notional)));
        }

        if (Math.Abs(booked.Price - confirmed.Price) > tolerances.PriceAbsoluteTolerance)
        {
            mismatches.Add(new FieldMismatch(BreakField.Price, FormatPrice(booked.Price), FormatPrice(confirmed.Price)));
        }

        if (!DatesWithin(booked.TradeDate, confirmed.TradeDate, tolerances.TradeDateToleranceDays))
        {
            mismatches.Add(new FieldMismatch(BreakField.TradeDate, FormatDate(booked.TradeDate), FormatDate(confirmed.TradeDate)));
        }

        if (!DatesWithin(booked.ValueDate, confirmed.ValueDate, tolerances.ValueDateToleranceDays))
        {
            mismatches.Add(new FieldMismatch(BreakField.ValueDate, FormatDate(booked.ValueDate), FormatDate(confirmed.ValueDate)));
        }

        CompareMaturity(mismatches, booked.MaturityDate, confirmed.MaturityDate, tolerances.MaturityDateToleranceDays);

        return mismatches.Count == 0
            ? MatchEvaluation.Matched()
            : MatchEvaluation.WithBreaks(mismatches);
    }

    private static void CompareMaturity(
        List<FieldMismatch> mismatches,
        DateOnly? booked,
        DateOnly? confirmed,
        int toleranceDays)
    {
        if (booked is null && confirmed is null)
        {
            return;
        }

        if (booked is null || confirmed is null || !DatesWithin(booked.Value, confirmed.Value, toleranceDays))
        {
            mismatches.Add(new FieldMismatch(BreakField.MaturityDate, FormatDate(booked), FormatDate(confirmed)));
        }
    }

    private static bool SameLabel(string left, string right) =>
        string.Equals(TradeEconomics.NormalizeLabel(left), TradeEconomics.NormalizeLabel(right), StringComparison.OrdinalIgnoreCase);

    private static bool NotionalWithin(decimal booked, decimal confirmed, MatchTolerances tolerances)
    {
        var difference = Math.Abs(booked - confirmed);
        var relativeBand = Math.Abs(booked) * tolerances.NotionalRelativeTolerance;
        var allowed = Math.Max(tolerances.NotionalAbsoluteTolerance, relativeBand);
        return difference <= allowed;
    }

    private static bool DatesWithin(DateOnly left, DateOnly right, int toleranceDays) =>
        Math.Abs(left.DayNumber - right.DayNumber) <= toleranceDays;

    private static string FormatPrice(decimal value) => value.ToString("0.########", CultureInfo.InvariantCulture);

    private static string FormatNotional(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string FormatDate(DateOnly? value) =>
        value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";
}
