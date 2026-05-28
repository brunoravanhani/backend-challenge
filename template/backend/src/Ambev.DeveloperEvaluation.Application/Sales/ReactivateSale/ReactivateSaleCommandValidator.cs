using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.ReactivateSale;

/// <summary>
/// Validator for ReactivateSaleCommand.
/// </summary>
public class ReactivateSaleCommandValidator : AbstractValidator<ReactivateSaleCommand>
{
    public ReactivateSaleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
