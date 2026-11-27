namespace NardiTech.TradeVerify.Domain;

public sealed class MatchEvaluation
{
    private MatchEvaluation(MatchOutcome outcome, IReadOnlyList<FieldMismatch> mismatches)
    {
        Outcome = outcome;
        Mismatches = mismatches;
    }

    public MatchOutcome Outcome { get; }

    public IReadOnlyList<FieldMismatch> Mismatches { get; }

    public static MatchEvaluation Matched() => new(MatchOutcome.Matched, Array.Empty<FieldMismatch>());

    public static MatchEvaluation Unmatched() => new(MatchOutcome.Unmatched, Array.Empty<FieldMismatch>());

    public static MatchEvaluation WithBreaks(IReadOnlyList<FieldMismatch> mismatches)
    {
        if (mismatches is null || mismatches.Count == 0)
        {
            throw new DomainException("A break evaluation needs at least one mismatch.");
        }

        return new MatchEvaluation(MatchOutcome.Break, mismatches);
    }
}
