using AutoMapper;
using MediatR;
using FluentValidation;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Common.Messaging;
using Ambev.DeveloperEvaluation.Application.Sales.Events;

namespace Ambev.DeveloperEvaluation.Application.Sales.CreateSale;

/// <summary>
/// Handler for processing CreateSaleCommand requests.
/// </summary>
public class CreateSaleHandler : IRequestHandler<CreateSaleCommand, CreateSaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly IEventPublisher _eventPublisher;

    public CreateSaleHandler(ISaleRepository saleRepository, IMapper mapper, IEventPublisher eventPublisher)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _eventPublisher = eventPublisher;
    }

    public async Task<CreateSaleResult> Handle(CreateSaleCommand command, CancellationToken cancellationToken)
    {
        var validator = new CreateSaleCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var saleNumber = await _saleRepository.GetNextSaleNumberAsync(cancellationToken);
        var sale = new Sale(saleNumber, command.CustomerId, command.Branch);
        sale.SaleDate = command.SaleDate == default ? sale.SaleDate : command.SaleDate;

        foreach (var itemCmd in command.Items)
        {
            var item = new SaleItem(itemCmd.ProductId, itemCmd.Quantity, itemCmd.UnitPrice);
            sale.AddItem(item);
        }

        var created = await _saleRepository.CreateAsync(sale, cancellationToken);

        await _eventPublisher.PublishAsync(new SaleCreatedEvent
        {
            SaleId = created.Id,
            SaleNumber = created.SaleNumber,
            SaleDate = created.SaleDate,
            CustomerId = created.CustomerId,
            Branch = created.Branch,
            TotalAmount = created.TotalAmount
        }, cancellationToken);

        return _mapper.Map<CreateSaleResult>(created);
    }
}
