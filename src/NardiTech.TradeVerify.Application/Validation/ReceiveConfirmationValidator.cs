using FluentValidation;
using NardiTech.TradeVerify.Application.Contracts;

namespace NardiTech.TradeVerify.Application.Validation;

public sealed class ReceiveConfirmationValidator : AbstractValidator<ReceiveConfirmationCommand>
{
    public ReceiveConfirmationValidator()
    {
        RuleFor(command => command.ConfirmationReference)
            .NotEmpty()
            .MaximumLength(40)
            .Matches("^[A-Za-z0-9][A-Za-z0-9-]{2,39}$")
            .WithMessage("Confirmation reference must be 3-40 letters, digits, or hyphens.");
        RuleFor(command => command.TradeReference)
            .NotEmpty()
            .MaximumLength(40)
            .Matches("^[A-Za-z0-9][A-Za-z0-9-]{2,39}$")
            .WithMessage("Trade reference must be 3-40 letters, digits, or hyphens.");
        RuleFor(command => command.ProductType).IsInEnum();
        RuleFor(command => command.Direction).IsInEnum();
        RuleFor(command => command.CounterpartyName).NotEmpty().MaximumLength(120);
        RuleFor(command => command.Underlying).NotEmpty().MaximumLength(80);
        RuleFor(command => command.Currency)
            .NotEmpty()
            .Matches("^[A-Za-z]{3}$")
            .WithMessage("Currency must be a 3-letter code.");
        RuleFor(command => command.Notional).GreaterThan(0);
        RuleFor(command => command.Price).GreaterThan(0);
        RuleFor(command => command.ValueDate)
            .GreaterThanOrEqualTo(command => command.TradeDate)
            .WithMessage("Value date cannot be before the trade date.");
        RuleFor(command => command.MaturityDate)
            .Must((command, maturity) => EconomicsRules.IsMaturityValid(command.ProductType, command.ValueDate, maturity))
            .WithMessage("FX spot must not have a maturity date. Every other product needs a maturity date on or after the value date.");
    }
}
