using Ambev.DeveloperEvaluation.Application.Sales.ReactivateSale;
using Ambev.DeveloperEvaluation.Common.Messaging;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="ReactivateSaleHandler"/> class.
/// </summary>
public class ReactivateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ReactivateSaleHandler _handler;

    public ReactivateSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _eventPublisher = Substitute.For<IEventPublisher>();
        _handler = new ReactivateSaleHandler(_saleRepository, _eventPublisher, Substitute.For<ILogger<ReactivateSaleHandler>>());
    }

    private static Sale CreateCancelledSale()
    {
        var sale = new Sale("000001", Guid.NewGuid(), "Main Branch");
        sale.Id = Guid.NewGuid();
        sale.AddItem(new SaleItem(Guid.NewGuid(), 1, 10m));
        sale.Cancel();
        return sale;
    }

    private static Sale CreateActiveSale()
    {
        var sale = new Sale("000001", Guid.NewGuid(), "Main Branch");
        sale.Id = Guid.NewGuid();
        sale.AddItem(new SaleItem(Guid.NewGuid(), 1, 10m));
        return sale;
    }

    /// <summary>
    /// Tests that a cancelled sale is successfully reactivated.
    /// </summary>
    [Fact(DisplayName = "Given cancelled sale ID When reactivating sale Then returns success response")]
    public async Task Handle_CancelledSale_ReactivatesAndReturnsSuccess()
    {
        // Given
        var sale = CreateCancelledSale();
        var command = new ReactivateSaleCommand { Id = sale.Id };

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
                       .Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        sale.IsCancelled.Should().BeFalse();
        await _saleRepository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that reactivating a non-existent sale throws KeyNotFoundException.
    /// </summary>
    [Fact(DisplayName = "Given non-existent sale ID When reactivating sale Then throws KeyNotFoundException")]
    public async Task Handle_SaleNotFound_ThrowsKeyNotFoundException()
    {
        // Given
        var command = new ReactivateSaleCommand { Id = Guid.NewGuid() };

        _saleRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>())
                       .Returns((Sale?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<KeyNotFoundException>()
                 .WithMessage($"*{command.Id}*");
    }

    /// <summary>
    /// Tests that reactivating an already active sale throws DomainException.
    /// </summary>
    [Fact(DisplayName = "Given active sale ID When reactivating sale Then throws DomainException")]
    public async Task Handle_SaleAlreadyActive_ThrowsDomainException()
    {
        // Given
        var sale = CreateActiveSale();
        var command = new ReactivateSaleCommand { Id = sale.Id };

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
    [Fact(DisplayName = "Given empty sale ID When reactivating sale Then throws validation exception")]
    public async Task Handle_EmptyId_ThrowsValidationException()
    {
        // Given
        var command = new ReactivateSaleCommand { Id = Guid.Empty };

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }
}
