using Microsoft.AspNetCore.Mvc;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Reconciliation;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Api.Controllers;

[ApiController]
[Route("api/breaks")]
public sealed class BreaksController : ControllerBase
{
    private readonly IReconciliationQueryService _queries;
    private readonly IBreakWorkflowService _workflow;

    public BreaksController(IReconciliationQueryService queries, IBreakWorkflowService workflow)
    {
        _queries = queries;
        _workflow = workflow;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BreakDto>>> List([FromQuery] BreakStatus? status, CancellationToken cancellationToken) =>
        Ok(await _queries.ListBreaksAsync(status, cancellationToken));

    [HttpPost("{id:guid}/resolve")]
    public async Task<ActionResult<BreakDto>> Resolve(Guid id, CancellationToken cancellationToken) =>
        Ok(await _workflow.ResolveAsync(id, cancellationToken));
}
