using Ambev.DeveloperEvaluation.Domain.Common;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents an individual item within a sale.
///
/// Business rules enforced:
/// - Maximum of 20 identical items per sale item.
/// - Quantities below 4: no discount (0%).
/// - Quantities from 4 to 9: 10% discount applied automatically.
/// - Quantities from 10 to 20: 20% discount applied automatically.
/// </summary>
public class SaleItem : BaseEntity
{
    public const int MaxQuantity = 20;
    private const int MinQuantityForDiscount = 4;
    private const int MinQuantityForHigherDiscount = 10;
    private const decimal LowDiscountRate = 0.10m;
    private const decimal HighDiscountRate = 0.20m;

    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal DiscountRate { get; private set; }
    public decimal TotalAmount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid SaleId { get; set; }

    public SaleItem() => CreatedAt = DateTime.UtcNow;

    public SaleItem(Guid productId, int quantity, decimal unitPrice)
    {
        ValidateQuantity(quantity);
        ValidateUnitPrice(unitPrice);

        ProductId = productId;
        UnitPrice = unitPrice;
        ApplyQuantity(quantity);
        CreatedAt = DateTime.UtcNow;
    }

    public void SetQuantity(int quantity)
    {
        ValidateQuantity(quantity);
        ApplyQuantity(quantity);
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetUnitPrice(decimal unitPrice)
    {
        ValidateUnitPrice(unitPrice);
        UnitPrice = unitPrice;
        TotalAmount = CalculateTotalAmount();
        UpdatedAt = DateTime.UtcNow;
    }

    // Sets Quantity, DiscountRate and TotalAmount without touching UpdatedAt.
    // Used by the constructor (not an update) and by SetQuantity (which sets UpdatedAt itself).
    private void ApplyQuantity(int quantity)
    {
        Quantity = quantity;
        DiscountRate = CalculateDiscountRate(quantity);
        TotalAmount = CalculateTotalAmount();
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        if (quantity > MaxQuantity)
            throw new DomainException($"Cannot sell more than {MaxQuantity} identical items.");
    }

    private static void ValidateUnitPrice(decimal unitPrice)
    {
        if (unitPrice <= 0)
            throw new DomainException("Unit price must be greater than zero.");
    }

    private static decimal CalculateDiscountRate(int quantity) => quantity switch
    {
        >= MinQuantityForHigherDiscount => HighDiscountRate,
        >= MinQuantityForDiscount       => LowDiscountRate,
        _                               => 0m
    };

    private decimal CalculateTotalAmount() =>
        Quantity * UnitPrice * (1 - DiscountRate);
}
