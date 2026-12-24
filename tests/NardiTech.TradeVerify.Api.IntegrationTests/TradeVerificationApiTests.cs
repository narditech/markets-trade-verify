using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Reconciliation;
using NardiTech.TradeVerify.Domain;
using NardiTech.TradeVerify.Infrastructure.Persistence;

namespace NardiTech.TradeVerify.Api.IntegrationTests;

[Collection(SqlServerCollection.Name)]
public sealed class TradeVerificationApiTests : IAsyncLifetime
{
    private readonly SqlServerFixture _sql;
    private TradeVerifyApiFactory? _factory;
    private HttpClient? _client;

    private HttpClient Client => _client ?? throw new InvalidOperationException("The test client was not created.");

    public TradeVerificationApiTests(SqlServerFixture sql) => _sql = sql;

    public Task InitializeAsync()
    {
        _factory = new TradeVerifyApiFactory(_sql.ConnectionString);
        _client = _factory.CreateClient();
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        _client?.Dispose();
        _factory?.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Health_endpoints_report_live_and_ready()
    {
        var live = await Client.GetAsync("/health");
        var ready = await Client.GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ready.StatusCode);
    }

    [Fact]
    public async Task Booking_persists_the_trade_and_publishes_trade_booked()
    {
        var reference = NewReference("TRD");
        using var created = await BookAsync(reference);

        Assert.Equal("Booked", created.RootElement.GetProperty("status").GetString());

        var fetched = await Client.GetFromJsonAsync<JsonElement>($"/api/trades/{created.RootElement.GetProperty("id").GetGuid()}");
        Assert.Equal(reference, fetched.GetProperty("tradeReference").GetString());
        Assert.Equal("Helios Capital Markets", fetched.GetProperty("counterpartyName").GetString());

        var log = _factory!.Services.GetRequiredService<IPublishedTradeEventLog>();
        Assert.Contains(log.Events, evt => evt.EventType == "trade-booked" && evt.TradeReference == reference);
    }

    [Fact]
    public async Task Exact_confirmation_moves_the_trade_to_matched()
    {
        var reference = NewReference("TRD");
        await BookAsync(reference);
        await ConfirmAsync(NewReference("CONF"), reference, price: 1.0850m);

        var trade = await FindTradeAsync(reference);
        Assert.Equal("Matched", trade.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Confirmation_received_before_the_booking_still_matches()
    {
        var reference = NewReference("TRD");
        await ConfirmAsync(NewReference("CONF"), reference, price: 1.0850m);
        await BookAsync(reference);

        var trade = await FindTradeAsync(reference);
        Assert.Equal("Matched", trade.GetProperty("status").GetString());

        var log = _factory!.Services.GetRequiredService<IPublishedTradeEventLog>();
        Assert.Contains(log.Events, evt => evt.EventType == "confirmation-received" && evt.TradeReference == reference);
        Assert.Contains(log.Events, evt => evt.EventType == "trade-booked" && evt.TradeReference == reference);
    }

    [Fact]
    public async Task Price_outside_tolerance_flags_an_open_price_break()
    {
        var reference = NewReference("TRD");
        await BookAsync(reference, price: 1.0850m);
        await ConfirmAsync(NewReference("CONF"), reference, price: 1.0900m);

        var trade = await FindTradeAsync(reference);
        Assert.Equal("Break", trade.GetProperty("status").GetString());

        var breaks = await Client.GetFromJsonAsync<JsonElement>("/api/breaks?status=Open");
        var match = breaks.EnumerateArray().First(item => item.GetProperty("tradeReference").GetString() == reference);
        Assert.Equal("Price", match.GetProperty("field").GetString());
        Assert.Equal("Open", match.GetProperty("status").GetString());

        var log = _factory!.Services.GetRequiredService<IPublishedTradeEventLog>();
        Assert.Contains(log.Events, evt => evt.EventType == "break-detected" && evt.TradeReference == reference);
    }

    [Fact]
    public async Task Invalid_booking_returns_400_and_a_duplicate_reference_returns_409()
    {
        var invalid = await Client.PostAsJsonAsync("/api/trades", new
        {
            tradeReference = "x",
            productType = "FxSpot",
            direction = "Buy",
            counterpartyName = "",
            underlying = "EUR/USD",
            notional = 0,
            currency = "EUR",
            price = 1.1,
            tradeDate = "2026-11-20",
            valueDate = "2026-11-24"
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

        var reference = NewReference("TRD");
        await BookAsync(reference);
        var duplicate = await Client.PostAsJsonAsync("/api/trades", BookingBody(reference, 1.0850m, null));
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task Matched_trade_can_settle_and_then_rejects_cancellation()
    {
        var reference = NewReference("TRD");
        using var created = await BookAsync(reference);
        var id = created.RootElement.GetProperty("id").GetGuid();
        await ConfirmAsync(NewReference("CONF"), reference, price: 1.0850m);

        var settled = await Client.PostAsync($"/api/trades/{id}/settle", content: null);
        var settledBody = await settled.Content.ReadAsStringAsync();
        Assert.True(settled.StatusCode == HttpStatusCode.OK, settledBody);
        Assert.Equal("Settled", JsonDocument.Parse(settledBody).RootElement.GetProperty("status").GetString());

        var cancel = await Client.PostAsync($"/api/trades/{id}/cancel", content: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancel.StatusCode);
    }

    [Fact]
    public async Task Resolving_a_break_keeps_the_trade_in_break_until_a_later_match()
    {
        var reference = NewReference("TRD");
        await BookAsync(reference, price: 1.0850m);
        await ConfirmAsync(NewReference("CONF"), reference, price: 1.0900m);

        var breaks = await Client.GetFromJsonAsync<JsonElement>("/api/breaks?status=Open");
        var item = breaks.EnumerateArray().First(row => row.GetProperty("tradeReference").GetString() == reference);
        var breakId = item.GetProperty("id").GetGuid();

        var resolved = await Client.PostAsync($"/api/breaks/{breakId}/resolve", content: null);
        var resolvedBody = await resolved.Content.ReadAsStringAsync();
        Assert.True(resolved.StatusCode == HttpStatusCode.OK, resolvedBody);
        Assert.Equal("Resolved", JsonDocument.Parse(resolvedBody).RootElement.GetProperty("status").GetString());

        var trade = await FindTradeAsync(reference);
        Assert.Equal("Break", trade.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Report_totals_match_the_trade_list_and_run_marks_a_lone_booking_pending()
    {
        var reference = NewReference("TRD");
        await BookAsync(reference);

        var before = await FindTradeAsync(reference);
        Assert.Equal("Booked", before.GetProperty("status").GetString());

        var run = await Client.PostAsync("/api/reconciliation/run", content: null);
        Assert.Equal(HttpStatusCode.OK, run.StatusCode);

        var after = await FindTradeAsync(reference);
        Assert.Equal("PendingMatch", after.GetProperty("status").GetString());

        var trades = await Client.GetFromJsonAsync<JsonElement>("/api/trades");
        var report = await Client.GetFromJsonAsync<JsonElement>("/api/reconciliation/report");
        Assert.Equal(trades.GetArrayLength(), report.GetProperty("totalTrades").GetInt32());
        Assert.True(report.GetProperty("unmatched").GetInt32() >= 1);
    }

    [Fact]
    public async Task Booking_the_same_reference_at_the_same_time_keeps_one_trade_and_answers_conflict()
    {
        for (var round = 0; round < 5; round++)
        {
            var body = BookingBody(NewReference("TRD"), price: 1.0850m, maturity: null);
            var responses = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Client.PostAsJsonAsync("/api/trades", body)));

            Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
            Assert.All(
                responses.Where(response => response.StatusCode != HttpStatusCode.Created),
                response => Assert.Equal(HttpStatusCode.Conflict, response.StatusCode));
        }
    }

    [Fact]
    public async Task Matching_the_same_trade_at_the_same_time_opens_each_break_once()
    {
        for (var round = 0; round < 5; round++)
        {
            var reference = NewReference("TRD");
            using var trade = await BookAsync(reference);
            await ConfirmAsync(NewReference("CONF"), reference, price: 1.2000m);
            var id = trade.RootElement.GetProperty("id").GetGuid();

            var responses = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Client.PostAsync($"/api/trades/{id}/match", null)));

            Assert.All(responses, response => Assert.Equal(HttpStatusCode.OK, response.StatusCode));
            var breaks = await Client.GetFromJsonAsync<JsonElement>("/api/breaks?status=Open");
            Assert.Single(breaks.EnumerateArray(), item => item.GetProperty("tradeReference").GetString() == reference);
        }
    }

    [Fact]
    public async Task A_match_that_started_before_the_settlement_cannot_undo_it()
    {
        var reference = NewReference("TRD");
        using var trade = await BookAsync(reference);
        await ConfirmAsync(NewReference("CONF"), reference, price: 1.0850m);
        var id = trade.RootElement.GetProperty("id").GetGuid();

        await using var scope = _factory!.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<TradeVerifyDbContext>();
        await db.Trades.SingleAsync(item => item.Id == id);

        var settle = await Client.PostAsync($"/api/trades/{id}/settle", null);
        Assert.Equal(HttpStatusCode.OK, settle.StatusCode);

        var matching = scope.ServiceProvider.GetRequiredService<IMatchingService>();
        await Assert.ThrowsAsync<DomainException>(() => matching.MatchTradeAsync(id, CancellationToken.None));

        Assert.Equal("Settled", (await FindTradeAsync(reference)).GetProperty("status").GetString());
    }

    private async Task<JsonDocument> BookAsync(string reference, decimal price = 1.0850m)
    {
        var response = await Client.PostAsJsonAsync("/api/trades", BookingBody(reference, price, null));
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created, body);
        return JsonDocument.Parse(body);
    }

    private async Task ConfirmAsync(string confirmationReference, string tradeReference, decimal price)
    {
        var response = await Client.PostAsJsonAsync("/api/confirmations", new
        {
            confirmationReference,
            tradeReference,
            productType = "FxSpot",
            direction = "Buy",
            counterpartyName = "Helios Capital Markets",
            underlying = "EUR/USD",
            notional = 1_000_000m,
            currency = "EUR",
            price,
            tradeDate = "2026-11-20",
            valueDate = "2026-11-24",
            maturityDate = (string?)null
        });
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created, body);
    }

    private async Task<JsonElement> FindTradeAsync(string reference)
    {
        var trades = await Client.GetFromJsonAsync<JsonElement>("/api/trades");
        return trades.EnumerateArray().First(trade => trade.GetProperty("tradeReference").GetString() == reference);
    }

    private static object BookingBody(string reference, decimal price, string? maturity) => new
    {
        tradeReference = reference,
        productType = "FxSpot",
        direction = "Buy",
        counterpartyName = "Helios Capital Markets",
        underlying = "EUR/USD",
        notional = 1_000_000m,
        currency = "EUR",
        price,
        tradeDate = "2026-11-20",
        valueDate = "2026-11-24",
        maturityDate = maturity
    };

    private static string NewReference(string prefix) =>
        $"{prefix}-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
}
