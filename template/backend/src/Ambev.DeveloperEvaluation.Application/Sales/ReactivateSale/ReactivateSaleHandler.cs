using MediatR;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Specifications;
using Ambev.DeveloperEvaluation.Common.Messaging;
using Ambev.DeveloperEvaluation.Application.Sales.Events;

namespace Ambev.DeveloperEvaluation.Application.Sales.ReactivateSale;

/// <summary>
/// Handler for processing ReactivateSaleCommand requests.
/// </summary>
public class ReactivateSaleHandler : IRequestHandler<ReactivateSaleCommand, ReactivateSaleResponse>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<ReactivateSaleHandler> _logger;

    public ReactivateSaleHandler(ISaleRepository saleRepository, IEventPublisher eventPublisher, ILogger<ReactivateSaleHandler> logger)
    {
        _saleRepository = saleRepository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task<ReactivateSaleResponse> Handle(ReactivateSaleCommand command, CancellationToken cancellationToken)
    {
        var validator = new ReactivateSaleCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = await _saleRepository.GetByIdAsync(command.Id, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {command.Id} not found.");

        var cancelledSaleSpec = new CancelledSaleSpecification();
        if (!cancelledSaleSpec.IsSatisfiedBy(sale))
            throw new DomainException($"Sale with ID {command.Id} is not cancelled.");

        sale.Reactivate();
        await _saleRepository.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishAsync(new SaleReactivatedEvent
        {
            SaleId = sale.Id,
            SaleNumber = sale.SaleNumber
        }, cancellationToken);

        _logger.LogInformation("Sale reactivated successfully. SaleId: {SaleId}, SaleNumber: {SaleNumber}",
            sale.Id, sale.SaleNumber);

        return new ReactivateSaleResponse { Success = true };
    }
}
