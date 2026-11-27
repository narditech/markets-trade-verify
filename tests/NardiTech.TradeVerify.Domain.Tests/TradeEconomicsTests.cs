using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Domain.Tests;

public sealed class TradeEconomicsTests
{
    [Fact]
    public void Create_normalizes_currency_and_collapses_whitespace()
    {
        var economics = DeskExamples.EurUsdSpot(counterparty: "  Helios   Capital   Markets  ", currency: "eur");

        Assert.Equal("Helios Capital Markets", economics.CounterpartyName);
        Assert.Equal("EUR", economics.Currency);
    }

    [Fact]
    public void Create_rounds_notional_to_cents_and_price_to_eight_decimals()
    {
        var economics = DeskExamples.EurUsdSpot(notional: 1.005m, price: 1.123456789m);

        Assert.Equal(1.01m, economics.Notional);
        Assert.Equal(1.12345679m, economics.Price);
    }

    [Fact]
    public void Spot_rejects_a_maturity_date()
    {
        var exception = Assert.Throws<DomainException>(() => TradeEconomics.Create(
            ProductType.FxSpot,
            TradeDirection.Buy,
            "Helios Capital Markets",
            "EUR/USD",
            1_000_000m,
            "EUR",
            1.08m,
            new DateOnly(2026, 11, 20),
            new DateOnly(2026, 11, 24),
            new DateOnly(2026, 12, 24)));

        Assert.Contains("maturity", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Forward_requires_a_maturity_date()
    {
        var exception = Assert.Throws<DomainException>(() => TradeEconomics.Create(
            ProductType.FxForward,
            TradeDirection.Sell,
            "Northwind Securities",
            "GBP/USD",
            1_000_000m,
            "GBP",
            1.27m,
            new DateOnly(2026, 11, 20),
            new DateOnly(2026, 11, 24),
            null));

        Assert.Contains("Maturity", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Notional_must_be_positive(decimal notional)
    {
        Assert.Throws<DomainException>(() => DeskExamples.EurUsdSpot(notional: notional));
    }

    [Fact]
    public void Price_must_be_positive()
    {
        Assert.Throws<DomainException>(() => DeskExamples.EurUsdSpot(price: 0m));
    }

    [Fact]
    public void Value_date_cannot_precede_the_trade_date()
    {
        Assert.Throws<DomainException>(() => DeskExamples.EurUsdSpot(
            tradeDate: new DateOnly(2026, 11, 24),
            valueDate: new DateOnly(2026, 11, 20)));
    }

    [Fact]
    public void Maturity_cannot_precede_the_value_date()
    {
        Assert.Throws<DomainException>(() => DeskExamples.GbpForward(
            valueDate: new DateOnly(2026, 11, 24),
            maturity: new DateOnly(2026, 11, 23)));
    }

    [Fact]
    public void Currency_must_be_three_letters()
    {
        Assert.Throws<DomainException>(() => DeskExamples.EurUsdSpot(currency: "EURO"));
    }
}
