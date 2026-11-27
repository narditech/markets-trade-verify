using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application;

/// <summary>
/// Fixed fictional bookings used to populate a local desk. Names and instruments are invented for this lab.
/// </summary>
public static class SampleDesk
{
    public static IReadOnlyList<BookTradeCommand> Bookings { get; } =
    [
        new(
            "TRD-2026-1001",
            ProductType.FxSpot,
            TradeDirection.Buy,
            "Helios Capital Markets",
            "EUR/USD",
            2_000_000m,
            "EUR",
            1.0852m,
            new DateOnly(2026, 11, 20),
            new DateOnly(2026, 11, 24),
            null),
        new(
            "TRD-2026-1002",
            ProductType.FxForward,
            TradeDirection.Sell,
            "Northwind Securities",
            "GBP/USD",
            1_500_000m,
            "GBP",
            1.2710m,
            new DateOnly(2026, 11, 20),
            new DateOnly(2026, 11, 24),
            new DateOnly(2027, 2, 24)),
        new(
            "TRD-2026-1003",
            ProductType.FixedIncomeBond,
            TradeDirection.Buy,
            "Lumen Asset Partners",
            "AURORA 4.250 15JUN2031",
            5_000_000m,
            "USD",
            98.125m,
            new DateOnly(2026, 11, 18),
            new DateOnly(2026, 11, 20),
            new DateOnly(2031, 6, 15)),
        new(
            "TRD-2026-1004",
            ProductType.VanillaOption,
            TradeDirection.Buy,
            "Cedar Ridge Funds",
            "EUR/USD CALL 1.10 20MAR2027",
            10_000_000m,
            "EUR",
            0.0125m,
            new DateOnly(2026, 11, 21),
            new DateOnly(2026, 11, 25),
            new DateOnly(2027, 3, 20)),
        new(
            "TRD-2026-1005",
            ProductType.InterestRateSwap,
            TradeDirection.Sell,
            "Helios Capital Markets",
            "USD IRS 5Y FIXED 3.10",
            25_000_000m,
            "USD",
            0.0310m,
            new DateOnly(2026, 11, 19),
            new DateOnly(2026, 11, 23),
            new DateOnly(2031, 11, 23))
    ];

    public static IReadOnlyList<ReceiveConfirmationCommand> Confirmations { get; } =
    [
        Echo(Bookings[0], "CONF-2026-1001"),
        Echo(Bookings[1], "CONF-2026-1002") with { Price = 1.2745m },
        Echo(Bookings[2], "CONF-2026-1003"),
        Echo(Bookings[4], "CONF-2026-1005") with { Notional = 25_500_000m }
    ];

    private static ReceiveConfirmationCommand Echo(BookTradeCommand booking, string confirmationReference) => new(
        confirmationReference,
        booking.TradeReference,
        booking.ProductType,
        booking.Direction,
        booking.CounterpartyName,
        booking.Underlying,
        booking.Notional,
        booking.Currency,
        booking.Price,
        booking.TradeDate,
        booking.ValueDate,
        booking.MaturityDate);
}
