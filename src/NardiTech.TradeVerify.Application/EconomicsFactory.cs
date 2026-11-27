using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application;

internal static class EconomicsFactory
{
    public static TradeEconomics FromBooking(BookTradeCommand command) => TradeEconomics.Create(
        command.ProductType,
        command.Direction,
        command.CounterpartyName,
        command.Underlying,
        command.Notional,
        command.Currency,
        command.Price,
        command.TradeDate,
        command.ValueDate,
        command.MaturityDate);

    public static TradeEconomics FromConfirmation(ReceiveConfirmationCommand command) => TradeEconomics.Create(
        command.ProductType,
        command.Direction,
        command.CounterpartyName,
        command.Underlying,
        command.Notional,
        command.Currency,
        command.Price,
        command.TradeDate,
        command.ValueDate,
        command.MaturityDate);
}
