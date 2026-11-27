namespace NardiTech.TradeVerify.Domain;

public static class TradeReferenceRules
{
    public const int MaxLength = 40;

    public static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("A reference is required.");
        }

        var normalized = value.Trim().ToUpperInvariant();
        if (normalized.Length > MaxLength)
        {
            throw new DomainException($"A reference cannot exceed {MaxLength} characters.");
        }

        return normalized;
    }
}
