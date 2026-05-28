using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.ReactivateSale;

/// <summary>
/// Validator for ReactivateSaleRequest.
/// </summary>
public class ReactivateSaleRequestValidator : AbstractValidator<ReactivateSaleRequest>
{
    public ReactivateSaleRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
