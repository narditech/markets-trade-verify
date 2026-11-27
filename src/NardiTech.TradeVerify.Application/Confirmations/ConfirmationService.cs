using FluentValidation;
using Microsoft.Extensions.Logging;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Contracts;
using NardiTech.TradeVerify.Application.Exceptions;
using NardiTech.TradeVerify.Application.Mapping;
using NardiTech.TradeVerify.Application.Messaging;
using NardiTech.TradeVerify.Application.Reconciliation;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Application.Confirmations;

public interface IConfirmationService
{
    Task<ConfirmationDto> ReceiveAsync(ReceiveConfirmationCommand command, CancellationToken cancellationToken);
}

public sealed class ConfirmationService : IConfirmationService
{
    private readonly IConfirmationRepository _confirmations;
    private readonly ITradeRepository _trades;
    private readonly IMatchingService _matching;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITradeEventPublisher _publisher;
    private readonly IValidator<ReceiveConfirmationCommand> _validator;
    private readonly TimeProvider _time;
    private readonly ILogger<ConfirmationService> _logger;

    public ConfirmationService(
        IConfirmationRepository confirmations,
        ITradeRepository trades,
        IMatchingService matching,
        IUnitOfWork unitOfWork,
        ITradeEventPublisher publisher,
        IValidator<ReceiveConfirmationCommand> validator,
        TimeProvider time,
        ILogger<ConfirmationService> logger)
    {
        _confirmations = confirmations;
        _trades = trades;
        _matching = matching;
        _unitOfWork = unitOfWork;
        _publisher = publisher;
        _validator = validator;
        _time = time;
        _logger = logger;
    }

    public async Task<ConfirmationDto> ReceiveAsync(ReceiveConfirmationCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var reference = TradeReferenceRules.Normalize(command.ConfirmationReference);
        if (await _confirmations.GetByReferenceAsync(reference, cancellationToken) is not null)
        {
            throw new ConflictException($"Confirmation reference {reference} already exists.");
        }

        var now = _time.GetUtcNow();
        var confirmation = Confirmation.Receive(reference, command.TradeReference, EconomicsFactory.FromConfirmation(command), now);
        await _confirmations.AddAsync(confirmation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await EventPublication.PublishAsync(
            () => _publisher.PublishConfirmationReceivedAsync(
                new ConfirmationReceivedEvent(
                    Guid.NewGuid(),
                    confirmation.Id,
                    confirmation.ConfirmationReference,
                    confirmation.TradeReference,
                    now),
                cancellationToken),
            _logger,
            "confirmation-received",
            confirmation.TradeReference);

        _logger.LogInformation(
            "Received confirmation {ConfirmationReference} for trade {TradeReference}",
            confirmation.ConfirmationReference,
            confirmation.TradeReference);

        var trade = await _trades.GetByReferenceAsync(confirmation.TradeReference, cancellationToken);
        if (trade is not null && trade.Status is not TradeStatus.Cancelled and not TradeStatus.Settled)
        {
            await _matching.MatchTradeAsync(trade.Id, cancellationToken);
        }

        return TradeMap.ToDto(confirmation);
    }
}
