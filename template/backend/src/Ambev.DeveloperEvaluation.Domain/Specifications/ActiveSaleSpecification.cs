using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Specifications;

/// <summary>
/// Specification that is satisfied when a sale is active (not cancelled).
/// </summary>
public class ActiveSaleSpecification : ISpecification<Sale>
{
    public bool IsSatisfiedBy(Sale sale) => !sale.IsCancelled;
}
