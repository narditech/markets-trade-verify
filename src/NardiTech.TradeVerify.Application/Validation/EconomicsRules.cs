using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Validation;

public static class EconomicsRules
{
    public static bool IsMaturityValid(ProductType productType, DateOnly valueDate, DateOnly? maturityDate)
    {
        if (productType != ProductType.FxSpot)
        {
            return maturityDate is { } maturity && maturity >= valueDate;
        }

        return maturityDate is null;
    }
}
