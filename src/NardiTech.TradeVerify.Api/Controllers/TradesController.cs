using Microsoft.AspNetCore.Mvc;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Reconciliation;
using NardiTech.TradeVerify.Application.Trades;

namespace NardiTech.TradeVerify.Api.Controllers;

[ApiController]
[Route("api/trades")]
public sealed class TradesController : ControllerBase
{
    private readonly ITradeBookingService _booking;
    private readonly ITradeLifecycleService _lifecycle;
    private readonly IMatchingService _matching;
    private readonly IReconciliationQueryService _queries;

    public TradesController(
        ITradeBookingService booking,
        ITradeLifecycleService lifecycle,
        IMatchingService matching,
        IReconciliationQueryService queries)
    {
        _booking = booking;
        _lifecycle = lifecycle;
        _matching = matching;
        _queries = queries;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TradeDto>>> List(CancellationToken cancellationToken) =>
        Ok(await _queries.ListTradesAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TradeDto>> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(await _queries.GetTradeAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<TradeDto>> Book([FromBody] BookTradeCommand command, CancellationToken cancellationToken)
    {
        var created = await _booking.BookAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<TradeDto>> Cancel(Guid id, CancellationToken cancellationToken) =>
        Ok(await _lifecycle.CancelAsync(id, cancellationToken));

    [HttpPost("{id:guid}/settle")]
    public async Task<ActionResult<TradeDto>> Settle(Guid id, CancellationToken cancellationToken) =>
        Ok(await _lifecycle.SettleAsync(id, cancellationToken));

    [HttpPost("{id:guid}/match")]
    public async Task<ActionResult<MatchRunDto>> Match(Guid id, CancellationToken cancellationToken) =>
        Ok(await _matching.MatchTradeAsync(id, cancellationToken));
}
