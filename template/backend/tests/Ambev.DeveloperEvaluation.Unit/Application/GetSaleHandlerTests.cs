using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="GetSaleHandler"/> class.
/// </summary>
public class GetSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly GetSaleHandler _handler;

    public GetSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetSaleHandler(_saleRepository, _mapper, Substitute.For<ILogger<GetSaleHandler>>());
    }

    private static Sale CreateSale()
    {
        var sale = new Sale("000001", Guid.NewGuid(), "Main Branch");
        sale.Id = Guid.NewGuid();
        sale.AddItem(new SaleItem(Guid.NewGuid(), 2, 15m));
        return sale;
    }

    /// <summary>
    /// Tests that a valid request returns the mapped sale result.
    /// </summary>
    [Fact(DisplayName = "Given existing sale ID When getting sale Then returns mapped result")]
    public async Task Handle_ValidRequest_ReturnsMappedResult()
    {
        // Given
        var sale = CreateSale();
        var command = new GetSaleCommand { Id = sale.Id };
        var expectedResult = new GetSaleResult { Id = sale.Id, SaleNumber = "000001" };

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
                       .Returns(sale);
        _mapper.Map<GetSaleResult>(sale)
               .Returns(expectedResult);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(expectedResult.Id);
        result.SaleNumber.Should().Be("000001");
    }

    /// <summary>
    /// Tests that getting a non-existent sale throws KeyNotFoundException.
    /// </summary>
    [Fact(DisplayName = "Given non-existent sale ID When getting sale Then throws KeyNotFoundException")]
    public async Task Handle_SaleNotFound_ThrowsKeyNotFoundException()
    {
        // Given
        var saleId = Guid.NewGuid();
        var command = new GetSaleCommand { Id = saleId };

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>())
                       .Returns((Sale?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<KeyNotFoundException>()
                 .WithMessage($"*{saleId}*");
    }

    /// <summary>
    /// Tests that an empty ID throws a validation exception.
    /// </summary>
    [Fact(DisplayName = "Given empty sale ID When getting sale Then throws validation exception")]
    public async Task Handle_EmptyId_ThrowsValidationException()
    {
        // Given
        var command = new GetSaleCommand { Id = Guid.Empty };

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }
}
