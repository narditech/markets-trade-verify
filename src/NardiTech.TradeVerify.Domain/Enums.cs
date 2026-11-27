namespace NardiTech.TradeVerify.Domain;

public enum ProductType
{
    FxSpot = 1,
    FxForward = 2,
    FixedIncomeBond = 3,
    VanillaOption = 4,
    InterestRateSwap = 5
}

public enum TradeDirection
{
    Buy = 1,
    Sell = 2
}

public enum TradeStatus
{
    Booked = 1,
    PendingMatch = 2,
    Matched = 3,
    Break = 4,
    Cancelled = 5,
    Settled = 6
}

public enum BreakField
{
    ProductType = 1,
    Direction = 2,
    Counterparty = 3,
    Underlying = 4,
    Currency = 5,
    Notional = 6,
    Price = 7,
    TradeDate = 8,
    ValueDate = 9,
    MaturityDate = 10
}

public enum BreakStatus
{
    Open = 1,
    Resolved = 2,
    Superseded = 3
}

public enum MatchOutcome
{
    Matched = 1,
    Break = 2,
    Unmatched = 3
}
