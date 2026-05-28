using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Unit tests for the Sale aggregate root.
///
/// Scenarios covered:
/// - Initial state after construction.
/// - AddItem: total recalculation, cross-product quantity cap enforcement.
/// - AddItems: batch add delegates the same rules.
/// - RemoveItem: total recalculation and not-found result.
/// - Cancel / Reactivate: status transitions and IsCancelled flag.
/// - TotalAmount reflects the correct discount tier of each item.
/// </summary>
public class SaleTests
{
    // -------------------------------------------------------------------------
    // Construction
    // -------------------------------------------------------------------------

    [Fact(DisplayName = "New sale should be Active with zero total")]
    public void Given_NewSale_When_Created_Then_ShouldBeActiveWithZeroTotal()
    {
        var sale = SaleTestData.GenerateValidSale();

        sale.Status.Should().Be(SaleStatus.Active);
        sale.TotalAmount.Should().Be(0m);
        sale.Items.Should().BeEmpty();
        sale.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Parameterized constructor should set SaleNumber, CustomerId and Branch")]
    public void Given_ValidArguments_When_ConstructorCalled_Then_PropertiesShouldBeSet()
    {
        var number = SaleTestData.GenerateSaleNumber();
        var customerId = SaleTestData.GenerateCustomerId();
        var branch = SaleTestData.GenerateBranch();

        var sale = new Sale(number, customerId, branch);

        sale.SaleNumber.Should().Be(number);
        sale.CustomerId.Should().Be(customerId);
        sale.Branch.Should().Be(branch);
    }

    // -------------------------------------------------------------------------
    // AddItem — total recalculation
    // -------------------------------------------------------------------------

    [Fact(DisplayName = "AddItem should increase TotalAmount by item's TotalAmount")]
    public void Given_EmptySale_When_ItemAdded_Then_TotalAmountShouldEqualItemTotal()
    {
        var sale = SaleTestData.GenerateValidSale();
        var item = SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 3, unitPrice: 10m);

        sale.AddItem(item);

        // qty 3 → no discount → 3 * 10 = 30
        sale.TotalAmount.Should().Be(30m);
    }

    [Fact(DisplayName = "AddItem should sum all items into TotalAmount")]
    public void Given_SaleWithOneItem_When_AnotherItemAdded_Then_TotalAmountShouldBeSum()
    {
        var sale = SaleTestData.GenerateValidSale();
        sale.AddItem(SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 3, unitPrice: 10m));  // 30
        sale.AddItem(SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 5, unitPrice: 10m));  // 5*10*0.9 = 45

        sale.TotalAmount.Should().Be(75m);
    }

    [Fact(DisplayName = "AddItem should set SaleId on the item")]
    public void Given_Sale_When_ItemAdded_Then_ItemSaleIdShouldMatchSaleId()
    {
        var sale = SaleTestData.GenerateValidSale();
        var item = SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 1);

        sale.AddItem(item);

        item.SaleId.Should().Be(sale.Id);
    }

    [Fact(DisplayName = "AddItem should add item to Items collection")]
    public void Given_EmptySale_When_ItemAdded_Then_ItemsShouldContainIt()
    {
        var sale = SaleTestData.GenerateValidSale();
        var item = SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 1);

        sale.AddItem(item);

        sale.Items.Should().ContainSingle().Which.Should().Be(item);
    }

    // -------------------------------------------------------------------------
    // AddItem — cross-product quantity cap (same ProductId across multiple lines)
    // -------------------------------------------------------------------------

    [Fact(DisplayName = "AddItem should throw when combined quantity for same product exceeds 20")]
    public void Given_ExistingItemOf15_When_AddingItemOf6_ThenShouldThrowDomainException()
    {
        var sale = SaleTestData.GenerateValidSale();
        var productId = SaleItemTestData.GenerateProductId();

        sale.AddItem(SaleTestData.CreateItem(productId, quantity: 15));

        var act = () => sale.AddItem(SaleTestData.CreateItem(productId, quantity: 6));

        act.Should().Throw<DomainException>()
            .WithMessage("*20*");
    }

    [Fact(DisplayName = "AddItem should allow combined quantity of exactly 20 for same product")]
    public void Given_ExistingItemOf10_When_AddingItemOf10_Then_ShouldSucceed()
    {
        var sale = SaleTestData.GenerateValidSale();
        var productId = SaleItemTestData.GenerateProductId();

        sale.AddItem(SaleTestData.CreateItem(productId, quantity: 10));
        var act = () => sale.AddItem(SaleTestData.CreateItem(productId, quantity: 10));

        act.Should().NotThrow();
        sale.Items.Sum(i => i.Quantity).Should().Be(20);
    }

    [Fact(DisplayName = "AddItem cap should only apply per product, not across different products")]
    public void Given_TwoDistinctProducts_When_EachHas20Items_Then_ShouldSucceed()
    {
        var sale = SaleTestData.GenerateValidSale();

        sale.AddItem(SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 20));
        var act = () => sale.AddItem(SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 20));

        act.Should().NotThrow();
        sale.Items.Should().HaveCount(2);
    }

    // -------------------------------------------------------------------------
    // AddItems
    // -------------------------------------------------------------------------

    [Fact(DisplayName = "AddItems should add all items and recalculate total")]
    public void Given_ListOfItems_When_AddItems_Then_AllItemsAddedAndTotalCorrect()
    {
        var sale = SaleTestData.GenerateValidSale();
        var items = new[]
        {
            SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 1, unitPrice: 10m), // 10
            SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 4, unitPrice: 10m), // 4*10*0.9 = 36
        };

        sale.AddItems(items);

        sale.Items.Should().HaveCount(2);
        sale.TotalAmount.Should().Be(46m);
    }

    [Fact(DisplayName = "AddItems should throw when any item violates the cross-product quantity cap")]
    public void Given_BatchWithDuplicateProductExceeding20_When_AddItems_Then_ShouldThrowDomainException()
    {
        var sale = SaleTestData.GenerateValidSale();
        var productId = SaleItemTestData.GenerateProductId();
        var items = new[]
        {
            SaleTestData.CreateItem(productId, quantity: 15),
            SaleTestData.CreateItem(productId, quantity: 10),
        };

        var act = () => sale.AddItems(items);

        act.Should().Throw<DomainException>();
    }

    // -------------------------------------------------------------------------
    // RemoveItem
    // -------------------------------------------------------------------------

    [Fact(DisplayName = "RemoveItem should remove the item and recalculate total")]
    public void Given_SaleWithItem_When_ItemRemoved_Then_TotalShouldDecrease()
    {
        var sale = SaleTestData.GenerateValidSale();
        var item = SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 3, unitPrice: 10m); // 30
        sale.AddItem(item);

        var removed = sale.RemoveItem(item.Id);

        removed.Should().BeTrue();
        sale.Items.Should().BeEmpty();
        sale.TotalAmount.Should().Be(0m);
    }

    [Fact(DisplayName = "RemoveItem should return false when item does not exist")]
    public void Given_Sale_When_RemovingNonExistentItem_Then_ShouldReturnFalse()
    {
        var sale = SaleTestData.GenerateValidSale();

        var removed = sale.RemoveItem(Guid.NewGuid());

        removed.Should().BeFalse();
    }

    [Fact(DisplayName = "RemoveItem should keep remaining items' total intact")]
    public void Given_SaleWithTwoItems_When_OneRemoved_Then_TotalShouldReflectRemainingItem()
    {
        var sale = SaleTestData.GenerateValidSale();
        var itemToRemove = SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 3, unitPrice: 10m); // 30
        var itemToKeep  = SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 5, unitPrice: 10m); // 45
        sale.AddItem(itemToRemove);
        sale.AddItem(itemToKeep);

        sale.RemoveItem(itemToRemove.Id);

        sale.TotalAmount.Should().Be(itemToKeep.TotalAmount);
    }

    // -------------------------------------------------------------------------
    // Cancel / Reactivate
    // -------------------------------------------------------------------------

    [Fact(DisplayName = "Cancel should set status to Cancelled")]
    public void Given_ActiveSale_When_Cancelled_Then_StatusShouldBeCancelled()
    {
        var sale = SaleTestData.GenerateValidSale();

        sale.Cancel();

        sale.Status.Should().Be(SaleStatus.Cancelled);
        sale.IsCancelled.Should().BeTrue();
    }

    [Fact(DisplayName = "Cancel should set UpdatedAt")]
    public void Given_ActiveSale_When_Cancelled_Then_UpdatedAtShouldBeSet()
    {
        var sale = SaleTestData.GenerateValidSale();

        sale.Cancel();

        sale.UpdatedAt.Should().NotBeNull();
    }

    [Fact(DisplayName = "Reactivate should set status back to Active")]
    public void Given_CancelledSale_When_Reactivated_Then_StatusShouldBeActive()
    {
        var sale = SaleTestData.GenerateValidSale();
        sale.Cancel();

        sale.Reactivate();

        sale.Status.Should().Be(SaleStatus.Active);
        sale.IsCancelled.Should().BeFalse();
    }

    [Fact(DisplayName = "Reactivate should set UpdatedAt")]
    public void Given_CancelledSale_When_Reactivated_Then_UpdatedAtShouldBeSet()
    {
        var sale = SaleTestData.GenerateValidSale();
        sale.Cancel();

        sale.Reactivate();

        sale.UpdatedAt.Should().NotBeNull();
    }

    // -------------------------------------------------------------------------
    // TotalAmount reflects discount tiers
    // -------------------------------------------------------------------------

    [Fact(DisplayName = "TotalAmount should reflect 10% discount for item with 4-9 quantity")]
    public void Given_ItemWithQuantity5_When_Added_Then_TotalShouldApplyTenPercentDiscount()
    {
        var sale = SaleTestData.GenerateValidSale();
        sale.AddItem(SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 5, unitPrice: 10m));

        // 5 * 10 * 0.90 = 45
        sale.TotalAmount.Should().Be(45m);
    }

    [Fact(DisplayName = "TotalAmount should reflect 20% discount for item with 10-20 quantity")]
    public void Given_ItemWithQuantity10_When_Added_Then_TotalShouldApplyTwentyPercentDiscount()
    {
        var sale = SaleTestData.GenerateValidSale();
        sale.AddItem(SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 10, unitPrice: 10m));

        // 10 * 10 * 0.80 = 80
        sale.TotalAmount.Should().Be(80m);
    }

    [Fact(DisplayName = "TotalAmount should have no discount for item with quantity below 4")]
    public void Given_ItemWithQuantity3_When_Added_Then_TotalShouldHaveNoDiscount()
    {
        var sale = SaleTestData.GenerateValidSale();
        sale.AddItem(SaleTestData.CreateItem(SaleItemTestData.GenerateProductId(), quantity: 3, unitPrice: 10m));

        // 3 * 10 * 1.0 = 30
        sale.TotalAmount.Should().Be(30m);
    }
}
