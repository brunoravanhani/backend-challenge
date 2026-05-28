using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.ReactivateSale;

/// <summary>
/// Command for reactivating a cancelled sale.
/// </summary>
public class ReactivateSaleCommand : IRequest<ReactivateSaleResponse>
{
    public Guid Id { get; set; }
}
