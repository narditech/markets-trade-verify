using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Validation;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Tests;

public sealed class ValidationAndSampleTests
{
    [Fact]
    public void Sample_bookings_and_confirmations_pass_validation()
    {
        var bookings = new BookTradeValidator();
        var confirmations = new ReceiveConfirmationValidator();

        Assert.All(SampleDesk.Bookings, command => Assert.True(bookings.Validate(command).IsValid));
        Assert.All(SampleDesk.Confirmations, command => Assert.True(confirmations.Validate(command).IsValid));
        Assert.Equal(5, SampleDesk.Bookings.Count);
        Assert.Equal(4, SampleDesk.Confirmations.Count);
        Assert.DoesNotContain(SampleDesk.Confirmations, command => command.TradeReference == "TRD-2026-1004");
    }

    [Fact]
    public void Book_validator_rejects_notional_currency_dates_and_spot_maturity()
    {
        var validator = new BookTradeValidator();
        var command = new BookTradeCommand(
            "NO",
            ProductType.FxSpot,
            TradeDirection.Buy,
            "",
            "",
            0m,
            "EU",
            0m,
            new DateOnly(2026, 11, 24),
            new DateOnly(2026, 11, 20),
            new DateOnly(2026, 12, 1));

        var result = validator.Validate(command);
        var fields = result.Errors.Select(error => error.PropertyName).ToHashSet();

        Assert.False(result.IsValid);
        Assert.Contains(nameof(BookTradeCommand.TradeReference), fields);
        Assert.Contains(nameof(BookTradeCommand.CounterpartyName), fields);
        Assert.Contains(nameof(BookTradeCommand.Underlying), fields);
        Assert.Contains(nameof(BookTradeCommand.Notional), fields);
        Assert.Contains(nameof(BookTradeCommand.Currency), fields);
        Assert.Contains(nameof(BookTradeCommand.Price), fields);
        Assert.Contains(nameof(BookTradeCommand.ValueDate), fields);
        Assert.Contains(nameof(BookTradeCommand.MaturityDate), fields);
    }

    [Fact]
    public void Forward_without_maturity_fails_validation()
    {
        var validator = new BookTradeValidator();
        var command = ValidBooking() with { ProductType = ProductType.FxForward, MaturityDate = null };

        var result = validator.Validate(command);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(BookTradeCommand.MaturityDate));
    }

    [Fact]
    public void Confirmation_validator_requires_both_references()
    {
        var validator = new ReceiveConfirmationValidator();
        var command = new ReceiveConfirmationCommand(
            "",
            "",
            ProductType.FxSpot,
            TradeDirection.Buy,
            "Helios Capital Markets",
            "EUR/USD",
            1_000_000m,
            "EUR",
            1.08m,
            new DateOnly(2026, 11, 20),
            new DateOnly(2026, 11, 24),
            null);

        var result = validator.Validate(command);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ReceiveConfirmationCommand.ConfirmationReference));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(ReceiveConfirmationCommand.TradeReference));
    }

    private static BookTradeCommand ValidBooking() => new(
        "TRD-UNIT-1",
        ProductType.FxSpot,
        TradeDirection.Buy,
        "Helios Capital Markets",
        "EUR/USD",
        1_000_000m,
        "EUR",
        1.0850m,
        new DateOnly(2026, 11, 20),
        new DateOnly(2026, 11, 24),
        null);
}
