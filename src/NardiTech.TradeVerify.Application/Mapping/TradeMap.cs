using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Mapping;

internal static class TradeMap
{
    public static TradeDto ToDto(Trade trade) => new(
        trade.Id,
        trade.TradeReference,
        trade.Economics.ProductType.ToString(),
        trade.Economics.Direction.ToString(),
        trade.Economics.CounterpartyName,
        trade.Economics.Underlying,
        trade.Economics.Notional,
        trade.Economics.Currency,
        trade.Economics.Price,
        trade.Economics.TradeDate,
        trade.Economics.ValueDate,
        trade.Economics.MaturityDate,
        trade.Status.ToString(),
        trade.BookedAt,
        trade.UpdatedAt);

    public static ConfirmationDto ToDto(Confirmation confirmation) => new(
        confirmation.Id,
        confirmation.ConfirmationReference,
        confirmation.TradeReference,
        confirmation.Economics.ProductType.ToString(),
        confirmation.Economics.Direction.ToString(),
        confirmation.Economics.CounterpartyName,
        confirmation.Economics.Underlying,
        confirmation.Economics.Notional,
        confirmation.Economics.Currency,
        confirmation.Economics.Price,
        confirmation.Economics.TradeDate,
        confirmation.Economics.ValueDate,
        confirmation.Economics.MaturityDate,
        confirmation.ReceivedAt);
}
