using Microsoft.Extensions.Logging;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Exceptions;
using NardiTech.TradeVerify.Application.Mapping;

namespace NardiTech.TradeVerify.Application.Trades;

public interface ITradeLifecycleService
{
    Task<TradeDto> CancelAsync(Guid tradeId, CancellationToken cancellationToken);

    Task<TradeDto> SettleAsync(Guid tradeId, CancellationToken cancellationToken);
}

public sealed class TradeLifecycleService : ITradeLifecycleService
{
    private readonly ITradeRepository _trades;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _time;
    private readonly ILogger<TradeLifecycleService> _logger;

    public TradeLifecycleService(
        ITradeRepository trades,
        IUnitOfWork unitOfWork,
        TimeProvider time,
        ILogger<TradeLifecycleService> logger)
    {
        _trades = trades;
        _unitOfWork = unitOfWork;
        _time = time;
        _logger = logger;
    }

    public async Task<TradeDto> CancelAsync(Guid tradeId, CancellationToken cancellationToken)
    {
        var trade = await _trades.GetByIdAsync(tradeId, cancellationToken)
            ?? throw new NotFoundException($"Trade {tradeId} was not found.");
        trade.Cancel(_time.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Cancelled trade {TradeReference}", trade.TradeReference);
        return TradeMap.ToDto(trade);
    }

    public async Task<TradeDto> SettleAsync(Guid tradeId, CancellationToken cancellationToken)
    {
        var trade = await _trades.GetByIdAsync(tradeId, cancellationToken)
            ?? throw new NotFoundException($"Trade {tradeId} was not found.");
        trade.MarkSettled(_time.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Settled trade {TradeReference}", trade.TradeReference);
        return TradeMap.ToDto(trade);
    }
}
