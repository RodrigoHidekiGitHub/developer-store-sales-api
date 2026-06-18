using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Sales;
using Xunit;

namespace DeveloperStore.UnitTests;

public sealed class SaleTests
{
    [Fact]
    public void Constructor_ShouldCalculateTotalAmount()
    {
        var sale = CreateSale(new[]
        {
            new SaleItem(Guid.NewGuid(), "Product A", 4, 100),
            new SaleItem(Guid.NewGuid(), "Product B", 10, 50)
        });

        Assert.Equal(760, sale.TotalAmount);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenSaleHasNoItems()
    {
        Assert.Throws<DomainException>(() => CreateSale(Array.Empty<SaleItem>()));
    }

    [Fact]
    public void Cancel_ShouldSetSaleAsCancelledAndZeroTotal()
    {
        var sale = CreateSale(new[] { new SaleItem(Guid.NewGuid(), "Product A", 4, 100) });

        sale.Cancel();

        Assert.True(sale.IsCancelled);
        Assert.Equal(0, sale.TotalAmount);
    }

    [Fact]
    public void CancelItem_ShouldCancelItemAndRecalculateSaleTotal()
    {
        var productA = new SaleItem(Guid.NewGuid(), "Product A", 4, 100);
        var productB = new SaleItem(Guid.NewGuid(), "Product B", 10, 50);
        var sale = CreateSale(new[] { productA, productB });

        sale.CancelItem(productA.Id);

        Assert.True(productA.IsCancelled);
        Assert.Equal(400, sale.TotalAmount);
    }

    private static Sale CreateSale(IEnumerable<SaleItem> items)
    {
        return new Sale(
            "SALE-001",
            DateTime.UtcNow,
            Guid.NewGuid(),
            "Rodrigo Customer",
            Guid.NewGuid(),
            "Main Branch",
            items);
    }
}
