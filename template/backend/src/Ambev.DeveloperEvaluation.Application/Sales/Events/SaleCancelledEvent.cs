namespace Ambev.DeveloperEvaluation.Application.Sales.Events;

/// <summary>
/// Event published when a sale is successfully cancelled.
/// </summary>
public class SaleCancelledEvent
{
    public Guid SaleId { get; init; }
    public string SaleNumber { get; init; } = string.Empty;
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
}
