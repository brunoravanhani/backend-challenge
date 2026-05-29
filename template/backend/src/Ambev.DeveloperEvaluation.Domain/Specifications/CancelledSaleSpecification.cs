using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Specifications;

/// <summary>
/// Specification that is satisfied when a sale is cancelled.
/// </summary>
public class CancelledSaleSpecification : ISpecification<Sale>
{
    public bool IsSatisfiedBy(Sale sale) => sale.IsCancelled;
}
