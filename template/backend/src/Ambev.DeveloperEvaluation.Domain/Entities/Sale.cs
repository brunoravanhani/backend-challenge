using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Aggregate root for the sales domain.
/// Owns the items collection and enforces cross-item business rules.
/// </summary>
public class Sale : BaseEntity
{
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public Guid CustomerId { get; set; }
    public string Branch { get; set; } = string.Empty;
    public decimal TotalAmount { get; private set; }
    public SaleStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public ICollection<SaleItem> Items { get; private set; } = new List<SaleItem>();

    public Sale()
    {
        CreatedAt = DateTime.UtcNow;
        SaleDate = DateTime.UtcNow;
        Status = SaleStatus.Active;
    }

    public Sale(string saleNumber, Guid customerId, string branch) : this()
    {
        SaleNumber = saleNumber;
        CustomerId = customerId;
        Branch = branch;
    }

    public void AddItem(SaleItem item)
    {
        var existingQuantity = Items
            .Where(i => i.ProductId == item.ProductId)
            .Sum(i => i.Quantity);

        if (existingQuantity + item.Quantity > SaleItem.MaxQuantity)
            throw new DomainException(
                $"Cannot sell more than {SaleItem.MaxQuantity} identical items. " +
                $"Product already has {existingQuantity} unit(s) in this sale.");

        item.SaleId = Id;
        Items.Add(item);
        RefreshTotal();
    }

    public void AddItems(IEnumerable<SaleItem> items)
    {
        foreach (var item in items)
            AddItem(item);
    }

    public bool RemoveItem(Guid itemId)
    {
        var item = Items.FirstOrDefault(i => i.Id == itemId);
        if (item is null)
            return false;

        Items.Remove(item);
        RefreshTotal();
        return true;
    }

    public void Cancel()
    {
        Status = SaleStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reactivate()
    {
        Status = SaleStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsCancelled => Status == SaleStatus.Cancelled;

    private void RefreshTotal()
    {
        TotalAmount = Items.Sum(i => i.TotalAmount);
        UpdatedAt = DateTime.UtcNow;
    }
}
