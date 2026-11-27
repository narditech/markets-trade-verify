using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Domain.Tests;

public sealed class TradeMatcherTests
{
    [Fact]
    public void Exact_economics_match()
    {
        var booked = DeskExamples.EurUsdSpot();
        var evaluation = TradeMatcher.Evaluate(booked, DeskExamples.EurUsdSpot(), DeskExamples.Tolerances());

        Assert.Equal(MatchOutcome.Matched, evaluation.Outcome);
        Assert.Empty(evaluation.Mismatches);
    }

    [Fact]
    public void Missing_confirmation_is_unmatched_rather_than_a_field_break()
    {
        var evaluation = TradeMatcher.Evaluate(DeskExamples.EurUsdSpot(), null, MatchTolerances.Default);

        Assert.Equal(MatchOutcome.Unmatched, evaluation.Outcome);
        Assert.Empty(evaluation.Mismatches);
    }

    [Fact]
    public void Price_difference_equal_to_the_tolerance_matches()
    {
        var booked = DeskExamples.EurUsdSpot(price: 1.0850m);
        var confirmed = DeskExamples.EurUsdSpot(price: 1.0851m);

        var evaluation = TradeMatcher.Evaluate(booked, confirmed, DeskExamples.Tolerances(price: 0.0001m));

        Assert.Equal(MatchOutcome.Matched, evaluation.Outcome);
    }

    [Fact]
    public void Price_difference_beyond_the_tolerance_is_a_price_break()
    {
        var booked = DeskExamples.EurUsdSpot(price: 1.0850m);
        var confirmed = DeskExamples.EurUsdSpot(price: 1.0852m);

        var evaluation = TradeMatcher.Evaluate(booked, confirmed, DeskExamples.Tolerances(price: 0.0001m));

        Assert.Equal(MatchOutcome.Break, evaluation.Outcome);
        var mismatch = Assert.Single(evaluation.Mismatches);
        Assert.Equal(BreakField.Price, mismatch.Field);
        Assert.Equal("1.085", mismatch.BookedValue);
        Assert.Equal("1.0852", mismatch.ConfirmedValue);
    }

    [Fact]
    public void Notional_within_the_absolute_tolerance_matches()
    {
        var booked = DeskExamples.EurUsdSpot(notional: 1_000_000m);
        var confirmed = DeskExamples.EurUsdSpot(notional: 1_000_001m);

        var evaluation = TradeMatcher.Evaluate(booked, confirmed, DeskExamples.Tolerances(notionalAbsolute: 1m));

        Assert.Equal(MatchOutcome.Matched, evaluation.Outcome);
    }

    [Fact]
    public void Notional_outside_absolute_but_inside_relative_tolerance_matches()
    {
        var booked = DeskExamples.EurUsdSpot(notional: 1_000_000m);
        var confirmed = DeskExamples.EurUsdSpot(notional: 1_005_000m);

        var evaluation = TradeMatcher.Evaluate(
            booked,
            confirmed,
            DeskExamples.Tolerances(notionalAbsolute: 1m, notionalRelative: 0.01m));

        Assert.Equal(MatchOutcome.Matched, evaluation.Outcome);
    }

    [Fact]
    public void Notional_outside_both_tolerances_breaks()
    {
        var booked = DeskExamples.EurUsdSpot(notional: 1_000_000m);
        var confirmed = DeskExamples.EurUsdSpot(notional: 1_010_000.01m);

        var evaluation = TradeMatcher.Evaluate(
            booked,
            confirmed,
            DeskExamples.Tolerances(notionalAbsolute: 1m, notionalRelative: 0.01m));

        Assert.Equal(MatchOutcome.Break, evaluation.Outcome);
        Assert.Contains(evaluation.Mismatches, mismatch => mismatch.Field == BreakField.Notional);
    }

    [Fact]
    public void Trade_date_on_the_tolerance_boundary_matches_and_beyond_it_breaks()
    {
        var booked = DeskExamples.EurUsdSpot(tradeDate: new DateOnly(2026, 11, 20));
        var oneDayLater = DeskExamples.EurUsdSpot(tradeDate: new DateOnly(2026, 11, 21));
        var twoDaysLater = DeskExamples.EurUsdSpot(tradeDate: new DateOnly(2026, 11, 22));

        Assert.Equal(
            MatchOutcome.Matched,
            TradeMatcher.Evaluate(booked, oneDayLater, DeskExamples.Tolerances(tradeDateDays: 1)).Outcome);
        var broken = TradeMatcher.Evaluate(booked, twoDaysLater, DeskExamples.Tolerances(tradeDateDays: 1));
        Assert.Contains(broken.Mismatches, mismatch => mismatch.Field == BreakField.TradeDate);
    }

    [Fact]
    public void Value_date_and_maturity_tolerances_are_inclusive()
    {
        var booked = DeskExamples.GbpForward();
        var shifted = DeskExamples.GbpForward(
            valueDate: new DateOnly(2026, 11, 25),
            maturity: new DateOnly(2027, 2, 25));

        var inside = TradeMatcher.Evaluate(booked, shifted, DeskExamples.Tolerances(valueDateDays: 1, maturityDays: 1));
        var outside = TradeMatcher.Evaluate(booked, shifted, DeskExamples.Tolerances());

        Assert.Equal(MatchOutcome.Matched, inside.Outcome);
        Assert.Contains(outside.Mismatches, mismatch => mismatch.Field == BreakField.ValueDate);
        Assert.Contains(outside.Mismatches, mismatch => mismatch.Field == BreakField.MaturityDate);
    }

    [Fact]
    public void Counterparty_and_underlying_compare_case_insensitively()
    {
        var booked = DeskExamples.EurUsdSpot();
        var confirmed = DeskExamples.EurUsdSpot(counterparty: "helios capital markets", underlying: "eur/usd");

        var evaluation = TradeMatcher.Evaluate(booked, confirmed, MatchTolerances.Default);

        Assert.Equal(MatchOutcome.Matched, evaluation.Outcome);
    }

    [Fact]
    public void Direction_currency_and_product_mismatches_are_all_reported()
    {
        var booked = DeskExamples.EurUsdSpot();
        var confirmed = TradeEconomics.Create(
            ProductType.FxForward,
            TradeDirection.Sell,
            "Other Desk LLC",
            "GBP/USD",
            1_000_000m,
            "USD",
            1.0850m,
            new DateOnly(2026, 11, 20),
            new DateOnly(2026, 11, 24),
            new DateOnly(2027, 2, 24));

        var evaluation = TradeMatcher.Evaluate(booked, confirmed, MatchTolerances.Default);
        var fields = evaluation.Mismatches.Select(mismatch => mismatch.Field).ToHashSet();

        Assert.Equal(MatchOutcome.Break, evaluation.Outcome);
        Assert.Contains(BreakField.ProductType, fields);
        Assert.Contains(BreakField.Direction, fields);
        Assert.Contains(BreakField.Counterparty, fields);
        Assert.Contains(BreakField.Underlying, fields);
        Assert.Contains(BreakField.Currency, fields);
        Assert.Contains(BreakField.MaturityDate, fields);
    }

    [Fact]
    public void Spot_against_spot_does_not_raise_a_maturity_break()
    {
        var evaluation = TradeMatcher.Evaluate(DeskExamples.EurUsdSpot(), DeskExamples.EurUsdSpot(), MatchTolerances.Default);

        Assert.DoesNotContain(evaluation.Mismatches, mismatch => mismatch.Field == BreakField.MaturityDate);
    }
}
