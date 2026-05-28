using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Unit tests for SaleItem quantity-based discount tiers and quantity restrictions.
///
/// Business rules under test:
/// - Quantities 1–3:  no discount (0%).
/// - Quantities 4–9:  10% discount applied automatically.
/// - Quantities 10–20: 20% discount applied automatically.
/// - Quantities above 20: not allowed (DomainException).
/// </summary>
public class SaleItemTests
{
    // -------------------------------------------------------------------------
    // No-discount tier (quantity < 4)
    // -------------------------------------------------------------------------

    [Theory(DisplayName = "Quantities below 4 should have no discount and correct total")]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Given_QuantityBelowFour_When_Created_Then_DiscountRateIsZeroAndTotalIsCorrect(int quantity)
    {
        // Arrange
        var unitPrice = 10m;
        var item = new SaleItem(SaleItemTestData.GenerateProductId(), quantity, unitPrice);

        // Act & Assert
        item.DiscountRate.Should().Be(0m);
        item.TotalAmount.Should().Be(quantity * unitPrice);
    }

    // -------------------------------------------------------------------------
    // Low-discount tier (4 <= quantity <= 9)  →  10%
    // -------------------------------------------------------------------------

    [Fact(DisplayName = "Quantity of 4 should have 10% discount (boundary)")]
    public void Given_QuantityOf4_When_Created_Then_DiscountRateShouldBeTenPercent()
    {
        // Arrange & Act
        var item = SaleItemTestData.WithQuantityInLowDiscountTier(4);

        // Assert
        item.DiscountRate.Should().Be(0.10m);
    }

    [Fact(DisplayName = "Quantity of 9 should have 10% discount (boundary)")]
    public void Given_QuantityOf9_When_Created_Then_DiscountRateShouldBeTenPercent()
    {
        // Arrange & Act
        var item = SaleItemTestData.WithQuantityInLowDiscountTier(9);

        // Assert
        item.DiscountRate.Should().Be(0.10m);
    }

    // -------------------------------------------------------------------------
    // High-discount tier (10 <= quantity <= 20)  →  20%
    // -------------------------------------------------------------------------

    [Fact(DisplayName = "Quantity of 10 should have 20% discount (boundary)")]
    public void Given_QuantityOf10_When_Created_Then_DiscountRateShouldBeTwentyPercent()
    {
        // Arrange & Act
        var item = SaleItemTestData.WithQuantityInHighDiscountTier(10);

        // Assert
        item.DiscountRate.Should().Be(0.20m);
    }

    [Fact(DisplayName = "Quantity of 20 should have 20% discount (boundary)")]
    public void Given_QuantityOf20_When_Created_Then_DiscountRateShouldBeTwentyPercent()
    {
        // Arrange & Act
        var item = SaleItemTestData.WithQuantityInHighDiscountTier(20);

        // Assert
        item.DiscountRate.Should().Be(0.20m);
    }

    // -------------------------------------------------------------------------
    // Maximum quantity restriction  (quantity > 20)
    // -------------------------------------------------------------------------

    [Theory(DisplayName = "Quantities above 20 should throw DomainException")]
    [InlineData(21)]
    [InlineData(50)]
    [InlineData(100)]
    public void Given_QuantityAbove20_When_Created_Then_ShouldThrowDomainException(int quantity)
    {
        // Arrange
        var act = () => new SaleItem(SaleItemTestData.GenerateProductId(), quantity, SaleItemTestData.GenerateUnitPrice());

        // Act & Assert
        act.Should().Throw<DomainException>();
    }

    [Theory(DisplayName = "Quantities above 20 should throw DomainException when set via SetQuantity")]
    [InlineData(21)]
    [InlineData(100)]
    public void Given_QuantityAbove20_When_SetQuantity_Then_ShouldThrowDomainException(int quantity)
    {
        // Arrange
        var item = SaleItemTestData.WithQuantityInHighDiscountTier(10);
        var act = () => item.SetQuantity(quantity);

        // Act & Assert
        act.Should().Throw<DomainException>();
    }

    // -------------------------------------------------------------------------
    // Discount tier transitions via SetQuantity
    // -------------------------------------------------------------------------

    [Fact(DisplayName = "Changing quantity from 5 to 2 should remove discount")]
    public void Given_QuantityOf5_When_SetQuantityTo2_Then_DiscountRateShouldBeZero()
    {
        // Arrange
        var item = SaleItemTestData.WithQuantityInLowDiscountTier(5);

        // Act
        item.SetQuantity(2);

        // Assert
        item.DiscountRate.Should().Be(0m);
    }

    [Fact(DisplayName = "Changing quantity from 3 to 4 should apply 10% discount")]
    public void Given_QuantityOf3_When_SetQuantityTo4_Then_DiscountRateShouldBeTenPercent()
    {
        // Arrange
        var item = SaleItemTestData.WithQuantityBelowDiscountThreshold(3);

        // Act
        item.SetQuantity(4);

        // Assert
        item.DiscountRate.Should().Be(0.10m);
    }

    [Fact(DisplayName = "Changing quantity from 5 to 10 should upgrade discount to 20%")]
    public void Given_QuantityOf5_When_SetQuantityTo10_Then_DiscountRateShouldBeTwentyPercent()
    {
        // Arrange
        var item = SaleItemTestData.WithQuantityInLowDiscountTier(5);

        // Act
        item.SetQuantity(10);

        // Assert
        item.DiscountRate.Should().Be(0.20m);
    }
}
