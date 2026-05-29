using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Validators;

/// <summary>
/// Contains unit tests for the <see cref="UpdateSaleCommandValidator"/> class.
/// </summary>
public class UpdateSaleCommandValidatorTests
{
    private readonly UpdateSaleCommandValidator _validator = new();

    private static UpdateSaleCommand ValidCommand() => new()
    {
        Id = Guid.NewGuid(),
        SaleDate = DateTime.UtcNow,
        CustomerId = Guid.NewGuid(),
        Branch = "Main Branch",
        Items = new List<UpdateSaleItemCommand>
        {
            new() { ProductId = Guid.NewGuid(), Quantity = 2, UnitPrice = 15m }
        }
    };

    [Fact(DisplayName = "Given valid command When validating Then passes validation")]
    public async Task Validate_ValidCommand_PassesValidation()
    {
        var result = await _validator.ValidateAsync(ValidCommand());
        result.IsValid.Should().BeTrue();
    }

    [Fact(DisplayName = "Given empty Id When validating Then fails validation")]
    public async Task Validate_EmptyId_FailsValidation()
    {
        var command = ValidCommand();
        command.Id = Guid.Empty;
        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.Id));
    }

    [Fact(DisplayName = "Given empty CustomerId When validating Then fails validation")]
    public async Task Validate_EmptyCustomerId_FailsValidation()
    {
        var command = ValidCommand();
        command.CustomerId = Guid.Empty;
        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.CustomerId));
    }

    [Fact(DisplayName = "Given empty Branch When validating Then fails validation")]
    public async Task Validate_EmptyBranch_FailsValidation()
    {
        var command = ValidCommand();
        command.Branch = string.Empty;
        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.Branch));
    }

    [Fact(DisplayName = "Given Branch exceeding 100 chars When validating Then fails validation")]
    public async Task Validate_BranchTooLong_FailsValidation()
    {
        var command = ValidCommand();
        command.Branch = new string('X', 101);
        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
    }

    [Fact(DisplayName = "Given empty Items list When validating Then fails validation")]
    public async Task Validate_EmptyItems_FailsValidation()
    {
        var command = ValidCommand();
        command.Items = new List<UpdateSaleItemCommand>();
        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.Items));
    }

    [Fact(DisplayName = "Given item with Quantity 0 When validating Then fails validation")]
    public async Task Validate_ItemQuantityZero_FailsValidation()
    {
        var command = ValidCommand();
        command.Items[0].Quantity = 0;
        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
    }

    [Fact(DisplayName = "Given item with Quantity greater than 20 When validating Then fails validation")]
    public async Task Validate_ItemQuantityExceedsMax_FailsValidation()
    {
        var command = ValidCommand();
        command.Items[0].Quantity = 21;
        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
    }

    [Fact(DisplayName = "Given item with UnitPrice 0 When validating Then fails validation")]
    public async Task Validate_ItemUnitPriceZero_FailsValidation()
    {
        var command = ValidCommand();
        command.Items[0].UnitPrice = 0m;
        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
    }

    [Fact(DisplayName = "Given item with empty ProductId When validating Then fails validation")]
    public async Task Validate_ItemEmptyProductId_FailsValidation()
    {
        var command = ValidCommand();
        command.Items[0].ProductId = Guid.Empty;
        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
    }
}
