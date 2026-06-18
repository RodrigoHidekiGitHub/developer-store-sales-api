using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Sales;
using Xunit;

namespace DeveloperStore.UnitTests;

public sealed class SaleItemTests
{
    [Theory]
    [InlineData(1, 100, 0.00, 100)]
    [InlineData(3, 100, 0.00, 300)]
    [InlineData(4, 100, 0.10, 360)]
    [InlineData(9, 100, 0.10, 810)]
    [InlineData(10, 100, 0.20, 800)]
    [InlineData(20, 100, 0.20, 1600)]
    public void Constructor_ShouldApplyDiscountRules(int quantity, decimal unitPrice, decimal expectedDiscount, decimal expectedTotal)
    {
        var item = new SaleItem(Guid.NewGuid(), "Product A", quantity, unitPrice);

        Assert.Equal(expectedDiscount, item.DiscountPercentage);
        Assert.Equal(expectedTotal, item.TotalAmount);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenQuantityIsGreaterThanTwenty()
    {
        Assert.Throws<DomainException>(() => new SaleItem(Guid.NewGuid(), "Product A", 21, 100));
    }

    [Fact]
    public void Cancel_ShouldSetItemAsCancelledAndZeroTotal()
    {
        var item = new SaleItem(Guid.NewGuid(), "Product A", 10, 100);

        item.Cancel();

        Assert.True(item.IsCancelled);
        Assert.Equal(0, item.TotalAmount);
        Assert.Equal(0, item.DiscountAmount);
    }
}
