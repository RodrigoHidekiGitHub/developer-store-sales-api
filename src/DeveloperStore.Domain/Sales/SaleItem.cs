using DeveloperStore.Domain.Common;

namespace DeveloperStore.Domain.Sales;

public sealed class SaleItem
{
    private const int MaximumQuantityPerProduct = 20;

    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public bool IsCancelled { get; private set; }

    private SaleItem()
    {
        ProductName = string.Empty;
    }

    public SaleItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName?.Trim() ?? string.Empty;
        Quantity = quantity;
        UnitPrice = unitPrice;

        Validate();
        RecalculateTotals();
    }

    public void Update(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        if (IsCancelled)
            throw new DomainException("Cannot update a cancelled sale item.");

        ProductId = productId;
        ProductName = productName?.Trim() ?? string.Empty;
        Quantity = quantity;
        UnitPrice = unitPrice;

        Validate();
        RecalculateTotals();
    }

    public void Cancel()
    {
        IsCancelled = true;
        TotalAmount = 0m;
        DiscountAmount = 0m;
    }

    private void Validate()
    {
        if (ProductId == Guid.Empty)
            throw new DomainException("Product id is required.");

        if (string.IsNullOrWhiteSpace(ProductName))
            throw new DomainException("Product name is required.");

        if (Quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        if (Quantity > MaximumQuantityPerProduct)
            throw new DomainException("Cannot sell more than 20 identical items.");

        if (UnitPrice <= 0)
            throw new DomainException("Unit price must be greater than zero.");
    }

    private void RecalculateTotals()
    {
        DiscountPercentage = Quantity switch
        {
            >= 10 and <= 20 => 0.20m,
            >= 4 => 0.10m,
            _ => 0m
        };

        var grossAmount = Quantity * UnitPrice;
        DiscountAmount = decimal.Round(grossAmount * DiscountPercentage, 2, MidpointRounding.AwayFromZero);
        TotalAmount = grossAmount - DiscountAmount;
    }
}
