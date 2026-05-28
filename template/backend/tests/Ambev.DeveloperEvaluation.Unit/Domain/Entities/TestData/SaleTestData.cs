using Ambev.DeveloperEvaluation.Domain.Entities;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

/// <summary>
/// Provides methods for generating Sale and SaleItem test data using the Bogus library.
/// Centralizes all Sale test data to ensure consistency across test cases.
/// </summary>
public static class SaleTestData
{
    private static readonly Faker Faker = new();

    public static string GenerateSaleNumber() => Faker.Random.AlphaNumeric(8).ToUpper();
    public static Guid GenerateCustomerId() => Faker.Random.Guid();
    public static string GenerateBranch() => Faker.Company.CompanyName();

    public static Sale GenerateValidSale() =>
        new(GenerateSaleNumber(), GenerateCustomerId(), GenerateBranch());

    /// <summary>Creates a SaleItem for a specific product with a fixed unit price, to keep total assertions deterministic.</summary>
    public static SaleItem CreateItem(Guid productId, int quantity, decimal unitPrice = 10m) =>
        new(productId, quantity, unitPrice);
}
