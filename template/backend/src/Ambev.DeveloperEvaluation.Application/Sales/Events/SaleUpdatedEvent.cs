namespace Ambev.DeveloperEvaluation.Application.Sales.Events;

/// <summary>
/// Event published when a sale is successfully updated.
/// </summary>
public class SaleUpdatedEvent
{
    public Guid SaleId { get; init; }
    public string SaleNumber { get; init; } = string.Empty;
    public DateTime SaleDate { get; init; }
    public Guid CustomerId { get; init; }
    public string Branch { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
}
