using Ambev.DeveloperEvaluation.Domain.Entities;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

/// <summary>
/// Provides methods for generating SaleItem test data using the Bogus library.
/// Centralizes all SaleItem test data to ensure consistency across test cases.
/// </summary>
public static class SaleItemTestData
{
    private static readonly Faker Faker = new();

    public static Guid GenerateProductId() => Faker.Random.Guid();

    public static decimal GenerateUnitPrice() => Faker.Random.Decimal(1m, 500m);

    /// <summary>Creates a SaleItem with a quantity in the no-discount tier (1–3).</summary>
    public static SaleItem WithQuantityBelowDiscountThreshold(int quantity = 3) =>
        new(GenerateProductId(), quantity, GenerateUnitPrice());

    /// <summary>Creates a SaleItem with a quantity in the 10% discount tier (4–9).</summary>
    public static SaleItem WithQuantityInLowDiscountTier(int quantity = 5) =>
        new(GenerateProductId(), quantity, GenerateUnitPrice());

    /// <summary>Creates a SaleItem with a quantity in the 20% discount tier (10–20).</summary>
    public static SaleItem WithQuantityInHighDiscountTier(int quantity = 15) =>
        new(GenerateProductId(), quantity, GenerateUnitPrice());
}
