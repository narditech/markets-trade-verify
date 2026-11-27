using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NardiTech.TradeVerify.Application.Matching;
using NardiTech.TradeVerify.Application.Reconciliation;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Tests;

public sealed class MatchingServiceTests
{
    private readonly FixedTimeProvider _time = new(new DateTimeOffset(2026, 11, 20, 15, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task Price_break_sets_status_records_the_field_and_publishes_break_detected()
    {
        var harness = CreateHarness();
        var trade = Trade.Book("TRD-1", Spot(1.0850m), _time.UtcNow);
        var confirmation = Confirmation.Receive("CONF-1", "TRD-1", Spot(1.0900m), _time.UtcNow);
        await harness.Trades.AddAsync(trade, CancellationToken.None);
        await harness.Confirmations.AddAsync(confirmation, CancellationToken.None);

        var result = await harness.Service.MatchTradeAsync(trade.Id, CancellationToken.None);

        Assert.Equal(nameof(MatchOutcome.Break), result.Outcome);
        Assert.Equal(nameof(TradeStatus.Break), result.Status);
        Assert.Equal(1, result.BreakFieldCount);
        var item = Assert.Single(harness.Store.Breaks);
        Assert.Equal(BreakField.Price, item.Field);
        Assert.Equal(BreakStatus.Open, item.Status);
        Assert.Equal("break-detected:Price", Assert.Single(harness.Publisher.Events));
        Assert.Equal(1, harness.UnitOfWork.Saves);
    }

    [Fact]
    public async Task Rematch_with_aligned_confirmation_supersedes_the_open_break()
    {
        var harness = CreateHarness();
        var trade = Trade.Book("TRD-2", Spot(1.0850m), _time.UtcNow);
        await harness.Trades.AddAsync(trade, CancellationToken.None);
        await harness.Confirmations.AddAsync(
            Confirmation.Receive("CONF-2A", "TRD-2", Spot(1.0900m), _time.UtcNow),
            CancellationToken.None);
        await harness.Service.MatchTradeAsync(trade.Id, CancellationToken.None);

        await harness.Confirmations.AddAsync(
            Confirmation.Receive("CONF-2B", "TRD-2", Spot(1.0850m), _time.UtcNow.AddMinutes(1)),
            CancellationToken.None);
        var second = await harness.Service.MatchTradeAsync(trade.Id, CancellationToken.None);

        Assert.Equal(nameof(MatchOutcome.Matched), second.Outcome);
        Assert.Equal(TradeStatus.Matched, trade.Status);
        Assert.Equal(2, harness.Store.Matches.Count);
        Assert.All(harness.Store.Breaks, item => Assert.Equal(BreakStatus.Superseded, item.Status));
        Assert.DoesNotContain(harness.Store.Breaks, item => item.Status == BreakStatus.Open);
    }

    [Fact]
    public async Task Missing_confirmation_moves_the_trade_to_pending_match_without_a_break_event()
    {
        var harness = CreateHarness();
        var trade = Trade.Book("TRD-3", Spot(1.0850m), _time.UtcNow);
        await harness.Trades.AddAsync(trade, CancellationToken.None);

        var result = await harness.Service.MatchTradeAsync(trade.Id, CancellationToken.None);

        Assert.Equal(nameof(MatchOutcome.Unmatched), result.Outcome);
        Assert.Equal(TradeStatus.PendingMatch, trade.Status);
        Assert.Empty(harness.Store.Breaks);
        Assert.Empty(harness.Publisher.Events);
        Assert.Equal(MatchOutcome.Unmatched, Assert.Single(harness.Store.Matches).Outcome);
    }

    private Harness CreateHarness()
    {
        var trades = new InMemoryTrades();
        var confirmations = new InMemoryConfirmations();
        var store = new InMemoryReconciliation();
        var unitOfWork = new CountingUnitOfWork();
        var publisher = new SpyPublisher();
        var service = new MatchingService(
            trades,
            confirmations,
            store,
            unitOfWork,
            publisher,
            Options.Create(new MatchingOptions()),
            _time,
            NullLogger<MatchingService>.Instance);
        return new Harness(trades, confirmations, store, unitOfWork, publisher, service);
    }

    private static TradeEconomics Spot(decimal price) => TradeEconomics.Create(
        ProductType.FxSpot,
        TradeDirection.Buy,
        "Helios Capital Markets",
        "EUR/USD",
        1_000_000m,
        "EUR",
        price,
        new DateOnly(2026, 11, 20),
        new DateOnly(2026, 11, 24),
        null);

    private sealed record Harness(
        InMemoryTrades Trades,
        InMemoryConfirmations Confirmations,
        InMemoryReconciliation Store,
        CountingUnitOfWork UnitOfWork,
        SpyPublisher Publisher,
        MatchingService Service);
}
