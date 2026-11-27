using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Domain.Tests;

public sealed class TradeLifecycleTests
{
    [Fact]
    public void Book_normalizes_the_reference_and_starts_as_booked()
    {
        var trade = Trade.Book(" trd-2026-1001 ", DeskExamples.EurUsdSpot(), DeskExamples.At);

        Assert.Equal("TRD-2026-1001", trade.TradeReference);
        Assert.Equal(TradeStatus.Booked, trade.Status);
        Assert.Equal(DeskExamples.At, trade.BookedAt);
    }

    [Fact]
    public void ApplyMatch_moves_a_booked_trade_to_matched_break_or_pending()
    {
        var matched = Trade.Book("TRD-1", DeskExamples.EurUsdSpot(), DeskExamples.At);
        matched.ApplyMatch(MatchOutcome.Matched, DeskExamples.At);
        var broken = Trade.Book("TRD-2", DeskExamples.EurUsdSpot(), DeskExamples.At);
        broken.ApplyMatch(MatchOutcome.Break, DeskExamples.At);
        var pending = Trade.Book("TRD-3", DeskExamples.EurUsdSpot(), DeskExamples.At);
        pending.ApplyMatch(MatchOutcome.Unmatched, DeskExamples.At);

        Assert.Equal(TradeStatus.Matched, matched.Status);
        Assert.Equal(TradeStatus.Break, broken.Status);
        Assert.Equal(TradeStatus.PendingMatch, pending.Status);
    }

    [Fact]
    public void Only_a_matched_trade_can_be_settled()
    {
        var trade = Trade.Book("TRD-1", DeskExamples.EurUsdSpot(), DeskExamples.At);
        trade.ApplyMatch(MatchOutcome.Break, DeskExamples.At);

        var exception = Assert.Throws<DomainException>(() => trade.MarkSettled(DeskExamples.At));

        Assert.Contains("matched", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void A_break_can_be_rematched_and_then_settled()
    {
        var trade = Trade.Book("TRD-1", DeskExamples.EurUsdSpot(), DeskExamples.At);
        trade.ApplyMatch(MatchOutcome.Break, DeskExamples.At);
        trade.ApplyMatch(MatchOutcome.Matched, DeskExamples.At);
        trade.MarkSettled(DeskExamples.At.AddDays(1));

        Assert.Equal(TradeStatus.Settled, trade.Status);
    }

    [Fact]
    public void Settled_and_cancelled_trades_reject_further_lifecycle_changes()
    {
        var settled = Trade.Book("TRD-1", DeskExamples.EurUsdSpot(), DeskExamples.At);
        settled.ApplyMatch(MatchOutcome.Matched, DeskExamples.At);
        settled.MarkSettled(DeskExamples.At);
        var cancelled = Trade.Book("TRD-2", DeskExamples.EurUsdSpot(), DeskExamples.At);
        cancelled.Cancel(DeskExamples.At);

        Assert.Throws<DomainException>(() => settled.Cancel(DeskExamples.At));
        Assert.Throws<DomainException>(() => settled.ApplyMatch(MatchOutcome.Break, DeskExamples.At));
        Assert.Throws<DomainException>(() => cancelled.Cancel(DeskExamples.At));
        Assert.Throws<DomainException>(() => cancelled.MarkSettled(DeskExamples.At));
    }

    [Fact]
    public void Open_break_can_be_resolved_once_and_cannot_be_superseded_afterwards()
    {
        var item = BreakItem.Open(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            new FieldMismatch(BreakField.Price, "1.085", "1.09"),
            DeskExamples.At);

        item.Resolve(DeskExamples.At.AddMinutes(5));

        Assert.Equal(BreakStatus.Resolved, item.Status);
        Assert.Equal(DeskExamples.At.AddMinutes(5), item.ResolvedAt);
        Assert.Throws<DomainException>(() => item.Resolve(DeskExamples.At.AddMinutes(6)));
        Assert.Throws<DomainException>(() => item.Supersede(DeskExamples.At.AddMinutes(6)));
    }

    [Fact]
    public void Negative_tolerances_are_rejected()
    {
        Assert.Throws<DomainException>(() => DeskExamples.Tolerances(price: -0.0001m));
        Assert.Throws<DomainException>(() => DeskExamples.Tolerances(notionalRelative: 1.5m));
        Assert.Throws<DomainException>(() => DeskExamples.Tolerances(tradeDateDays: -1));
    }
}
