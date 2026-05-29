using Ambev.DeveloperEvaluation.Application.Sales.CancelSale;
using Ambev.DeveloperEvaluation.Common.Messaging;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="CancelSaleHandler"/> class.
/// </summary>
public class CancelSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly CancelSaleHandler _handler;

    public CancelSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _eventPublisher = Substitute.For<IEventPublisher>();
        _handler = new CancelSaleHandler(_saleRepository, _eventPublisher, Substitute.For<ILogger<CancelSaleHandler>>());
    }

    private static Sale CreateActiveSale()
    {
        var sale = new Sale("000001", Guid.NewGuid(), "Main Branch");
        sale.Id = Guid.NewGuid();
        sale.AddItem(new SaleItem(Guid.NewGuid(), 1, 10m));
        return sale;
    }

    private static Sale CreateCancelledSale()
    {
        var sale = CreateActiveSale();
        sale.Cancel();
        return sale;
    }

    /// <summary>
    /// Tests that a valid cancel request cancels the sale and returns success.
    /// </summary>
    [Fact(DisplayName = "Given valid sale ID When cancelling sale Then returns success response")]
    public async Task Handle_ValidRequest_ReturnsSuccessResponse()
    {
        // Given
        var sale = CreateActiveSale();
        var command = new CancelSaleCommand { Id = sale.Id };

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
                       .Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        sale.IsCancelled.Should().BeTrue();
        await _saleRepository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that cancelling a non-existent sale throws KeyNotFoundException.
    /// </summary>
    [Fact(DisplayName = "Given non-existent sale ID When cancelling sale Then throws KeyNotFoundException")]
    public async Task Handle_SaleNotFound_ThrowsKeyNotFoundException()
    {
        // Given
        var command = new CancelSaleCommand { Id = Guid.NewGuid() };
        _saleRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>())
                       .Returns((Sale?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<KeyNotFoundException>()
                 .WithMessage($"*{command.Id}*");
    }

    /// <summary>
    /// Tests that cancelling an already cancelled sale throws DomainException.
    /// </summary>
    [Fact(DisplayName = "Given already cancelled sale When cancelling sale Then throws DomainException")]
    public async Task Handle_SaleAlreadyCancelled_ThrowsDomainException()
    {
        // Given
        var sale = CreateCancelledSale();
        var command = new CancelSaleCommand { Id = sale.Id };

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
                       .Returns(sale);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<DomainException>();
    }

    /// <summary>
    /// Tests that an empty ID throws a validation exception.
    /// </summary>
    [Fact(DisplayName = "Given empty sale ID When cancelling sale Then throws validation exception")]
    public async Task Handle_EmptyId_ThrowsValidationException()
    {
        // Given
        var command = new CancelSaleCommand { Id = Guid.Empty };

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }
}
