using FluentValidation;
using Microsoft.Extensions.Logging;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Exceptions;
using NardiTech.TradeVerify.Application.Mapping;
using NardiTech.TradeVerify.Application.Messaging;
using NardiTech.TradeVerify.Application.Reconciliation;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Trades;

public interface ITradeBookingService
{
    Task<TradeDto> BookAsync(BookTradeCommand command, CancellationToken cancellationToken);
}

public sealed class TradeBookingService : ITradeBookingService
{
    private readonly ITradeRepository _trades;
    private readonly IConfirmationRepository _confirmations;
    private readonly IMatchingService _matching;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITradeEventPublisher _publisher;
    private readonly IValidator<BookTradeCommand> _validator;
    private readonly TimeProvider _time;
    private readonly ILogger<TradeBookingService> _logger;

    public TradeBookingService(
        ITradeRepository trades,
        IConfirmationRepository confirmations,
        IMatchingService matching,
        IUnitOfWork unitOfWork,
        ITradeEventPublisher publisher,
        IValidator<BookTradeCommand> validator,
        TimeProvider time,
        ILogger<TradeBookingService> logger)
    {
        _trades = trades;
        _confirmations = confirmations;
        _matching = matching;
        _unitOfWork = unitOfWork;
        _publisher = publisher;
        _validator = validator;
        _time = time;
        _logger = logger;
    }

    public async Task<TradeDto> BookAsync(BookTradeCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var reference = TradeReferenceRules.Normalize(command.TradeReference);
        if (await _trades.GetByReferenceAsync(reference, cancellationToken) is not null)
        {
            throw new ConflictException($"Trade reference {reference} already exists.");
        }

        var now = _time.GetUtcNow();
        var trade = Trade.Book(reference, EconomicsFactory.FromBooking(command), now);
        await _trades.AddAsync(trade, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await EventPublication.PublishAsync(
            () => _publisher.PublishTradeBookedAsync(
                new TradeBookedEvent(Guid.NewGuid(), trade.Id, trade.TradeReference, trade.Economics.ProductType.ToString(), now),
                cancellationToken),
            _logger,
            "trade-booked",
            trade.TradeReference);

        _logger.LogInformation(
            "Booked trade {TradeReference} for {Counterparty} ({ProductType})",
            trade.TradeReference,
            trade.Economics.CounterpartyName,
            trade.Economics.ProductType);

        if (await _confirmations.FindLatestByTradeReferenceAsync(trade.TradeReference, cancellationToken) is not null)
        {
            await _matching.MatchTradeAsync(trade.Id, cancellationToken);
        }

        var current = await _trades.GetByIdAsync(trade.Id, cancellationToken) ?? trade;
        return TradeMap.ToDto(current);
    }
}
