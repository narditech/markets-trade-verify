using Microsoft.Extensions.Logging;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Exceptions;

namespace NardiTech.TradeVerify.Application.Reconciliation;

public interface IBreakWorkflowService
{
    Task<BreakDto> ResolveAsync(Guid breakId, CancellationToken cancellationToken);
}

public sealed class BreakWorkflowService : IBreakWorkflowService
{
    private readonly IReconciliationStore _store;
    private readonly IReconciliationReadStore _read;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _time;
    private readonly ILogger<BreakWorkflowService> _logger;

    public BreakWorkflowService(
        IReconciliationStore store,
        IReconciliationReadStore read,
        IUnitOfWork unitOfWork,
        TimeProvider time,
        ILogger<BreakWorkflowService> logger)
    {
        _store = store;
        _read = read;
        _unitOfWork = unitOfWork;
        _time = time;
        _logger = logger;
    }

    public async Task<BreakDto> ResolveAsync(Guid breakId, CancellationToken cancellationToken)
    {
        var item = await _store.GetBreakAsync(breakId, cancellationToken)
            ?? throw new NotFoundException($"Break {breakId} was not found.");
        item.Resolve(_time.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Resolved break {BreakId} on trade {TradeId} field {Field}", item.Id, item.TradeId, item.Field);
        return await _read.GetBreakAsync(breakId, cancellationToken)
            ?? throw new NotFoundException($"Break {breakId} was not found.");
    }
}
