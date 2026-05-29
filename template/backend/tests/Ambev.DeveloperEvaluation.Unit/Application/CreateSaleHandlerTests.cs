using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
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
/// Contains unit tests for the <see cref="CreateSaleHandler"/> class.
/// </summary>
public class CreateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly IEventPublisher _eventPublisher;
    private readonly CreateSaleHandler _handler;

    public CreateSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _eventPublisher = Substitute.For<IEventPublisher>();
        _handler = new CreateSaleHandler(_saleRepository, _mapper, _eventPublisher, Substitute.For<ILogger<CreateSaleHandler>>());
    }

    private static CreateSaleCommand ValidCommand() => new()
    {
        CustomerId = Guid.NewGuid(),
        Branch = "Main Branch",
        Items = new List<CreateSaleItemCommand>
        {
            new() { ProductId = Guid.NewGuid(), Quantity = 1, UnitPrice = 10.00m }
        }
    };

    /// <summary>
    /// Tests that a valid sale creation request is handled successfully.
    /// </summary>
    [Fact(DisplayName = "Given valid sale data When creating sale Then returns success response")]
    public async Task Handle_ValidRequest_ReturnsSuccessResponse()
    {
        // Given
        var command = ValidCommand();
        var expectedResult = new CreateSaleResult { Id = Guid.NewGuid(), SaleNumber = "000001" };

        _saleRepository.GetNextSaleNumberAsync(Arg.Any<CancellationToken>())
                       .Returns("000001");
        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
                       .Returns(ci => ci.Arg<Sale>());
        _mapper.Map<CreateSaleResult>(Arg.Any<Sale>())
               .Returns(expectedResult);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(expectedResult.Id);
        await _saleRepository.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that an invalid command (empty) throws a validation exception.
    /// </summary>
    [Fact(DisplayName = "Given invalid sale data When creating sale Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        // Given
        var command = new CreateSaleCommand(); // Missing required fields

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    /// <summary>
    /// Tests that the sale number from the repository is assigned to the created sale.
    /// </summary>
    [Fact(DisplayName = "Given valid command When handling Then sale is persisted with number from repository")]
    public async Task Handle_ValidRequest_SalePersistedWithGeneratedSaleNumber()
    {
        // Given
        const string generatedNumber = "000042";
        var command = ValidCommand();

        _saleRepository.GetNextSaleNumberAsync(Arg.Any<CancellationToken>())
                       .Returns(generatedNumber);

        Sale? capturedSale = null;
        _saleRepository.CreateAsync(Arg.Do<Sale>(s => capturedSale = s), Arg.Any<CancellationToken>())
                       .Returns(ci => ci.Arg<Sale>());
        _mapper.Map<CreateSaleResult>(Arg.Any<Sale>())
               .Returns(new CreateSaleResult());

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        capturedSale.Should().NotBeNull();
        capturedSale!.SaleNumber.Should().Be(generatedNumber);
    }

    /// <summary>
    /// Tests that GetNextSaleNumberAsync is called exactly once per request.
    /// </summary>
    [Fact(DisplayName = "Given valid command When handling Then GetNextSaleNumberAsync is called exactly once")]
    public async Task Handle_ValidRequest_CallsGetNextSaleNumberExactlyOnce()
    {
        // Given
        var command = ValidCommand();

        _saleRepository.GetNextSaleNumberAsync(Arg.Any<CancellationToken>())
                       .Returns("000001");
        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
                       .Returns(ci => ci.Arg<Sale>());
        _mapper.Map<CreateSaleResult>(Arg.Any<Sale>())
               .Returns(new CreateSaleResult());

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        await _saleRepository.Received(1).GetNextSaleNumberAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that all items from the command are added to the sale.
    /// </summary>
    [Fact(DisplayName = "Given command with multiple items When handling Then all items are added to the sale")]
    public async Task Handle_CommandWithMultipleItems_AllItemsAddedToSale()
    {
        // Given
        var command = new CreateSaleCommand
        {
            CustomerId = Guid.NewGuid(),
            Branch = "Branch A",
            Items = new List<CreateSaleItemCommand>
            {
                new() { ProductId = Guid.NewGuid(), Quantity = 2, UnitPrice = 5.00m },
                new() { ProductId = Guid.NewGuid(), Quantity = 3, UnitPrice = 15.00m }
            }
        };

        _saleRepository.GetNextSaleNumberAsync(Arg.Any<CancellationToken>())
                       .Returns("000001");

        Sale? capturedSale = null;
        _saleRepository.CreateAsync(Arg.Do<Sale>(s => capturedSale = s), Arg.Any<CancellationToken>())
                       .Returns(ci => ci.Arg<Sale>());
        _mapper.Map<CreateSaleResult>(Arg.Any<Sale>())
               .Returns(new CreateSaleResult());

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        capturedSale.Should().NotBeNull();
        capturedSale!.Items.Should().HaveCount(2);
    }

    /// <summary>
    /// Tests that the customer ID from the command is set on the persisted sale.
    /// </summary>
    [Fact(DisplayName = "Given valid command When handling Then sale is persisted with correct customer ID")]
    public async Task Handle_ValidRequest_SalePersistedWithCorrectCustomerId()
    {
        // Given
        var command = ValidCommand();

        _saleRepository.GetNextSaleNumberAsync(Arg.Any<CancellationToken>())
                       .Returns("000001");

        Sale? capturedSale = null;
        _saleRepository.CreateAsync(Arg.Do<Sale>(s => capturedSale = s), Arg.Any<CancellationToken>())
                       .Returns(ci => ci.Arg<Sale>());
        _mapper.Map<CreateSaleResult>(Arg.Any<Sale>())
               .Returns(new CreateSaleResult());

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        capturedSale.Should().NotBeNull();
        capturedSale!.CustomerId.Should().Be(command.CustomerId);
        capturedSale.Branch.Should().Be(command.Branch);
    }
}
