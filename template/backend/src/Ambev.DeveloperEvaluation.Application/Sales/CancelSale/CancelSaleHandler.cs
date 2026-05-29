using MediatR;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Specifications;
using Ambev.DeveloperEvaluation.Common.Messaging;
using Ambev.DeveloperEvaluation.Application.Sales.Events;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSale;

/// <summary>
/// Handler for processing CancelSaleCommand requests.
/// </summary>
public class CancelSaleHandler : IRequestHandler<CancelSaleCommand, CancelSaleResponse>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<CancelSaleHandler> _logger;

    public CancelSaleHandler(ISaleRepository saleRepository, IEventPublisher eventPublisher, ILogger<CancelSaleHandler> logger)
    {
        _saleRepository = saleRepository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task<CancelSaleResponse> Handle(CancelSaleCommand command, CancellationToken cancellationToken)
    {
        var validator = new CancelSaleCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = await _saleRepository.GetByIdAsync(command.Id, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {command.Id} not found.");

        var activeSaleSpec = new ActiveSaleSpecification();
        if (!activeSaleSpec.IsSatisfiedBy(sale))
            throw new DomainException($"Sale with ID {command.Id} is already cancelled.");

        sale.Cancel();
        await _saleRepository.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishAsync(new SaleCancelledEvent
        {
            SaleId = sale.Id,
            SaleNumber = sale.SaleNumber
        }, cancellationToken);

        _logger.LogInformation("Sale cancelled successfully. SaleId: {SaleId}, SaleNumber: {SaleNumber}",
            sale.Id, sale.SaleNumber);

        return new CancelSaleResponse { Success = true };
    }
}
