using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Domain.Tests;

internal static class DeskExamples
{
    public static readonly DateTimeOffset At = new(2026, 11, 20, 15, 0, 0, TimeSpan.Zero);

    public static TradeEconomics EurUsdSpot(
        decimal notional = 1_000_000m,
        decimal price = 1.0850m,
        string counterparty = "Helios Capital Markets",
        string underlying = "EUR/USD",
        TradeDirection direction = TradeDirection.Buy,
        string currency = "EUR",
        DateOnly? tradeDate = null,
        DateOnly? valueDate = null) =>
        TradeEconomics.Create(
            ProductType.FxSpot,
            direction,
            counterparty,
            underlying,
            notional,
            currency,
            price,
            tradeDate ?? new DateOnly(2026, 11, 20),
            valueDate ?? new DateOnly(2026, 11, 24),
            null);

    public static TradeEconomics GbpForward(
        decimal notional = 1_500_000m,
        decimal price = 1.2710m,
        DateOnly? maturity = null,
        DateOnly? tradeDate = null,
        DateOnly? valueDate = null) =>
        TradeEconomics.Create(
            ProductType.FxForward,
            TradeDirection.Sell,
            "Northwind Securities",
            "GBP/USD",
            notional,
            "GBP",
            price,
            tradeDate ?? new DateOnly(2026, 11, 20),
            valueDate ?? new DateOnly(2026, 11, 24),
            maturity ?? new DateOnly(2027, 2, 24));

    public static MatchTolerances Tolerances(
        decimal price = 0.0001m,
        decimal notionalAbsolute = 1m,
        decimal notionalRelative = 0m,
        int tradeDateDays = 0,
        int valueDateDays = 0,
        int maturityDays = 0) =>
        new(price, notionalAbsolute, notionalRelative, tradeDateDays, valueDateDays, maturityDays);
}
