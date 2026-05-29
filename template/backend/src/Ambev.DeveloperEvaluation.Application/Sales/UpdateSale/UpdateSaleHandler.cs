using AutoMapper;
using MediatR;
using FluentValidation;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Specifications;
using Ambev.DeveloperEvaluation.Common.Messaging;
using Ambev.DeveloperEvaluation.Application.Sales.Events;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

/// <summary>
/// Handler for processing UpdateSaleCommand requests.
/// Replaces all items of the sale with the new set provided.
/// </summary>
public class UpdateSaleHandler : IRequestHandler<UpdateSaleCommand, UpdateSaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly IEventPublisher _eventPublisher;

    public UpdateSaleHandler(ISaleRepository saleRepository, IMapper mapper, IEventPublisher eventPublisher)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _eventPublisher = eventPublisher;
    }

    public async Task<UpdateSaleResult> Handle(UpdateSaleCommand command, CancellationToken cancellationToken)
    {
        var validator = new UpdateSaleCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = await _saleRepository.GetByIdAsync(command.Id, cancellationToken) 
            ?? throw new KeyNotFoundException($"Sale with ID {command.Id} not found.");

        var activeSaleSpec = new ActiveSaleSpecification();
        if (!activeSaleSpec.IsSatisfiedBy(sale))
            throw new DomainException("Cannot update a cancelled sale.");

        sale.SaleDate = command.SaleDate;
        sale.CustomerId = command.CustomerId;
        sale.Branch = command.Branch;

        foreach (var itemId in sale.Items.Select(i => i.Id).ToList())
            sale.RemoveItem(itemId);

        foreach (var itemCmd in command.Items)
        {
            var item = new SaleItem(itemCmd.ProductId, itemCmd.Quantity, itemCmd.UnitPrice);
            sale.AddItem(item);
        }

        await _saleRepository.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishAsync(new SaleUpdatedEvent
        {
            SaleId = sale.Id,
            SaleNumber = sale.SaleNumber,
            SaleDate = sale.SaleDate,
            CustomerId = sale.CustomerId,
            Branch = sale.Branch,
            TotalAmount = sale.TotalAmount
        }, cancellationToken);

        return _mapper.Map<UpdateSaleResult>(sale);
    }
}
