using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Common.Messaging;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="UpdateSaleHandler"/> class.
/// </summary>
public class UpdateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly IEventPublisher _eventPublisher;
    private readonly UpdateSaleHandler _handler;

    public UpdateSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _eventPublisher = Substitute.For<IEventPublisher>();
        _handler = new UpdateSaleHandler(_saleRepository, _mapper, _eventPublisher, Substitute.For<ILogger<UpdateSaleHandler>>());
    }

    private static Sale CreateActiveSale()
    {
        var sale = new Sale("000001", Guid.NewGuid(), "Old Branch");
        sale.Id = Guid.NewGuid();
        sale.AddItem(new SaleItem(Guid.NewGuid(), 1, 10m));
        return sale;
    }

    private static UpdateSaleCommand ValidCommand(Guid saleId) => new()
    {
        Id = saleId,
        SaleDate = DateTime.UtcNow,
        CustomerId = Guid.NewGuid(),
        Branch = "Updated Branch",
        Items = new List<UpdateSaleItemCommand>
        {
            new() { ProductId = Guid.NewGuid(), Quantity = 2, UnitPrice = 20m }
        }
    };

    /// <summary>
    /// Tests that a valid update request updates the sale and returns result.
    /// </summary>
    [Fact(DisplayName = "Given valid update command When updating sale Then returns updated result")]
    public async Task Handle_ValidRequest_ReturnsUpdatedResult()
    {
        // Given
        var sale = CreateActiveSale();
        var command = ValidCommand(sale.Id);
        var expectedResult = new UpdateSaleResult { Id = sale.Id, Branch = "Updated Branch" };

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
                       .Returns(sale);
        _mapper.Map<UpdateSaleResult>(Arg.Any<Sale>())
               .Returns(expectedResult);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        sale.Branch.Should().Be("Updated Branch");
        sale.CustomerId.Should().Be(command.CustomerId);
        await _saleRepository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that all previous items are replaced with the items from the command.
    /// </summary>
    [Fact(DisplayName = "Given update command with new items When updating Then old items are replaced")]
    public async Task Handle_ValidRequest_ReplacesAllItems()
    {
        // Given
        var sale = CreateActiveSale();
        var command = ValidCommand(sale.Id);
        command.Items = new List<UpdateSaleItemCommand>
        {
            new() { ProductId = Guid.NewGuid(), Quantity = 3, UnitPrice = 5m },
            new() { ProductId = Guid.NewGuid(), Quantity = 1, UnitPrice = 50m }
        };

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
                       .Returns(sale);
        _mapper.Map<UpdateSaleResult>(Arg.Any<Sale>())
               .Returns(new UpdateSaleResult());

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        sale.Items.Should().HaveCount(2);
    }

    /// <summary>
    /// Tests that updating a non-existent sale throws KeyNotFoundException.
    /// </summary>
    [Fact(DisplayName = "Given non-existent sale ID When updating sale Then throws KeyNotFoundException")]
    public async Task Handle_SaleNotFound_ThrowsKeyNotFoundException()
    {
        // Given
        var saleId = Guid.NewGuid();
        var command = ValidCommand(saleId);

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>())
                       .Returns((Sale?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<KeyNotFoundException>()
                 .WithMessage($"*{saleId}*");
    }

    /// <summary>
    /// Tests that updating a cancelled sale throws DomainException.
    /// </summary>
    [Fact(DisplayName = "Given cancelled sale When updating sale Then throws DomainException")]
    public async Task Handle_CancelledSale_ThrowsDomainException()
    {
        // Given
        var sale = CreateActiveSale();
        sale.Cancel();
        var command = ValidCommand(sale.Id);

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
                       .Returns(sale);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<DomainException>();
    }

    /// <summary>
    /// Tests that an invalid command throws a validation exception.
    /// </summary>
    [Fact(DisplayName = "Given invalid update command When updating sale Then throws validation exception")]
    public async Task Handle_InvalidCommand_ThrowsValidationException()
    {
        // Given
        var command = new UpdateSaleCommand(); // empty, missing required fields

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }
}
