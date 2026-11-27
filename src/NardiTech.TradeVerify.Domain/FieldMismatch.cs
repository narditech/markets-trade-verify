namespace NardiTech.TradeVerify.Domain;

public sealed record FieldMismatch(BreakField Field, string BookedValue, string ConfirmedValue);
