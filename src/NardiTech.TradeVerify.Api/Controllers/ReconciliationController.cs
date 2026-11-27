using Microsoft.AspNetCore.Mvc;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Reconciliation;

namespace NardiTech.TradeVerify.Api.Controllers;

[ApiController]
[Route("api/reconciliation")]
public sealed class ReconciliationController : ControllerBase
{
    private readonly IReconciliationQueryService _queries;
    private readonly IMatchingService _matching;

    public ReconciliationController(IReconciliationQueryService queries, IMatchingService matching)
    {
        _queries = queries;
        _matching = matching;
    }

    [HttpGet("report")]
    public async Task<ActionResult<ReconciliationReportDto>> Report(CancellationToken cancellationToken) =>
        Ok(await _queries.GetReportAsync(cancellationToken));

    [HttpGet("matches")]
    public async Task<ActionResult<IReadOnlyList<MatchDto>>> Matches([FromQuery] int take = 100, CancellationToken cancellationToken = default)
    {
        var bounded = Math.Clamp(take, 1, 500);
        return Ok(await _queries.ListMatchesAsync(bounded, cancellationToken));
    }

    [HttpPost("run")]
    public async Task<ActionResult<MatchAllResultDto>> Run(CancellationToken cancellationToken) =>
        Ok(await _matching.MatchOpenTradesAsync(cancellationToken));
}
