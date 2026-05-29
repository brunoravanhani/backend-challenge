using Ambev.DeveloperEvaluation.Application.Sales.CancelSale;
using Ambev.DeveloperEvaluation.Application.Sales.DeleteSale;
using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Application.Sales.ReactivateSale;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Validators;

/// <summary>
/// Contains unit tests for simple ID-based sale command validators.
/// </summary>
public class SaleIdCommandValidatorTests
{
    [Fact(DisplayName = "CancelSaleCommandValidator - valid ID passes")]
    public async Task CancelSaleValidator_ValidId_Passes()
    {
        var validator = new CancelSaleCommandValidator();
        var result = await validator.ValidateAsync(new CancelSaleCommand { Id = Guid.NewGuid() });
        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "CancelSaleCommandValidator - empty ID fails")]
    public async Task CancelSaleValidator_EmptyId_Fails()
    {
        var validator = new CancelSaleCommandValidator();
        var result = await validator.ValidateAsync(new CancelSaleCommand { Id = Guid.Empty });
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Id");
    }

    [Fact(DisplayName = "DeleteSaleCommandValidator - valid ID passes")]
    public async Task DeleteSaleValidator_ValidId_Passes()
    {
        var validator = new DeleteSaleCommandValidator();
        var result = await validator.ValidateAsync(new DeleteSaleCommand { Id = Guid.NewGuid() });
        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "DeleteSaleCommandValidator - empty ID fails")]
    public async Task DeleteSaleValidator_EmptyId_Fails()
    {
        var validator = new DeleteSaleCommandValidator();
        var result = await validator.ValidateAsync(new DeleteSaleCommand { Id = Guid.Empty });
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Id");
    }

    [Fact(DisplayName = "GetSaleCommandValidator - valid ID passes")]
    public async Task GetSaleValidator_ValidId_Passes()
    {
        var validator = new GetSaleCommandValidator();
        var result = await validator.ValidateAsync(new GetSaleCommand { Id = Guid.NewGuid() });
        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "GetSaleCommandValidator - empty ID fails")]
    public async Task GetSaleValidator_EmptyId_Fails()
    {
        var validator = new GetSaleCommandValidator();
        var result = await validator.ValidateAsync(new GetSaleCommand { Id = Guid.Empty });
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Id");
    }

    [Fact(DisplayName = "ReactivateSaleCommandValidator - valid ID passes")]
    public async Task ReactivateSaleValidator_ValidId_Passes()
    {
        var validator = new ReactivateSaleCommandValidator();
        var result = await validator.ValidateAsync(new ReactivateSaleCommand { Id = Guid.NewGuid() });
        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "ReactivateSaleCommandValidator - empty ID fails")]
    public async Task ReactivateSaleValidator_EmptyId_Fails()
    {
        var validator = new ReactivateSaleCommandValidator();
        var result = await validator.ValidateAsync(new ReactivateSaleCommand { Id = Guid.Empty });
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Id");
    }
}
