namespace NardiTech.TradeVerify.Domain;

public sealed class TradeEconomics
{
    private TradeEconomics()
    {
    }

    public ProductType ProductType { get; private set; }

    public TradeDirection Direction { get; private set; }

    public string CounterpartyName { get; private set; } = "";

    public string Underlying { get; private set; } = "";

    public decimal Notional { get; private set; }

    public string Currency { get; private set; } = "";

    public decimal Price { get; private set; }

    public DateOnly TradeDate { get; private set; }

    public DateOnly ValueDate { get; private set; }

    public DateOnly? MaturityDate { get; private set; }

    public static string NormalizeLabel(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("A name is required.");
        }

        return string.Join(' ', value.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    public static TradeEconomics Create(
        ProductType productType,
        TradeDirection direction,
        string counterpartyName,
        string underlying,
        decimal notional,
        string currency,
        decimal price,
        DateOnly tradeDate,
        DateOnly valueDate,
        DateOnly? maturityDate)
    {
        if (!Enum.IsDefined(productType))
        {
            throw new DomainException("Product type is not recognized.");
        }

        if (!Enum.IsDefined(direction))
        {
            throw new DomainException("Direction is not recognized.");
        }

        var counterparty = NormalizeLabel(counterpartyName);
        var instrument = NormalizeLabel(underlying);
        if (counterparty.Length > 120)
        {
            throw new DomainException("Counterparty name cannot exceed 120 characters.");
        }

        if (instrument.Length > 80)
        {
            throw new DomainException("Underlying cannot exceed 80 characters.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new DomainException("Currency is required.");
        }

        var normalizedCurrency = currency.Trim().ToUpperInvariant();
        if (normalizedCurrency.Length != 3 || normalizedCurrency.Any(character => character is < 'A' or > 'Z'))
        {
            throw new DomainException("Currency must be a 3-letter code.");
        }

        var requiresMaturity = productType != ProductType.FxSpot;
        if (requiresMaturity && maturityDate is null)
        {
            throw new DomainException("Maturity date is required for this product.");
        }

        if (!requiresMaturity && maturityDate is not null)
        {
            throw new DomainException("FX spot trades do not carry a maturity date.");
        }

        if (valueDate < tradeDate)
        {
            throw new DomainException("Value date cannot be before the trade date.");
        }

        if (maturityDate is { } maturity && maturity < valueDate)
        {
            throw new DomainException("Maturity date cannot be before the value date.");
        }

        if (notional <= 0)
        {
            throw new DomainException("Notional must be positive.");
        }

        if (price <= 0)
        {
            throw new DomainException("Price must be positive.");
        }

        var roundedNotional = decimal.Round(notional, 2, MidpointRounding.AwayFromZero);
        var roundedPrice = decimal.Round(price, 8, MidpointRounding.AwayFromZero);
        if (roundedNotional <= 0 || roundedPrice <= 0)
        {
            throw new DomainException("Notional and price must remain positive after rounding.");
        }

        return new TradeEconomics
        {
            ProductType = productType,
            Direction = direction,
            CounterpartyName = counterparty,
            Underlying = instrument,
            Notional = roundedNotional,
            Currency = normalizedCurrency,
            Price = roundedPrice,
            TradeDate = tradeDate,
            ValueDate = valueDate,
            MaturityDate = maturityDate
        };
    }
}
