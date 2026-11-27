using Microsoft.AspNetCore.Mvc;
using NardiTech.TradeVerify.Application.Confirmations;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Reconciliation;

namespace NardiTech.TradeVerify.Api.Controllers;

[ApiController]
[Route("api/confirmations")]
public sealed class ConfirmationsController : ControllerBase
{
    private readonly IConfirmationService _confirmations;
    private readonly IReconciliationQueryService _queries;

    public ConfirmationsController(IConfirmationService confirmations, IReconciliationQueryService queries)
    {
        _confirmations = confirmations;
        _queries = queries;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ConfirmationDto>>> List(CancellationToken cancellationToken) =>
        Ok(await _queries.ListConfirmationsAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<ConfirmationDto>> Receive(
        [FromBody] ReceiveConfirmationCommand command,
        CancellationToken cancellationToken)
    {
        var created = await _confirmations.ReceiveAsync(command, cancellationToken);
        return Created($"/api/confirmations/{created.Id}", created);
    }
}
