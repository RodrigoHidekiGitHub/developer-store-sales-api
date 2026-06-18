using DeveloperStore.Domain.Common;

namespace DeveloperStore.Domain.Sales;

public sealed class Sale
{
    private readonly List<SaleItem> _items = new();

    public Guid Id { get; private set; }
    public string SaleNumber { get; private set; }
    public DateTime SaleDate { get; private set; }
    public Guid CustomerId { get; private set; }
    public string CustomerName { get; private set; }
    public Guid BranchId { get; private set; }
    public string BranchName { get; private set; }
    public decimal TotalAmount { get; private set; }
    public bool IsCancelled { get; private set; }
    public IReadOnlyCollection<SaleItem> Items => _items.AsReadOnly();

    private Sale()
    {
        SaleNumber = string.Empty;
        CustomerName = string.Empty;
        BranchName = string.Empty;
    }

    public Sale(string saleNumber, DateTime saleDate, Guid customerId, string customerName, Guid branchId, string branchName, IEnumerable<SaleItem> items)
    {
        Id = Guid.NewGuid();
        SaleNumber = saleNumber?.Trim() ?? string.Empty;
        SaleDate = saleDate;
        CustomerId = customerId;
        CustomerName = customerName?.Trim() ?? string.Empty;
        BranchId = branchId;
        BranchName = branchName?.Trim() ?? string.Empty;

        _items.AddRange(items ?? Enumerable.Empty<SaleItem>());

        Validate();
        RecalculateTotal();
    }

    public void Update(string saleNumber, DateTime saleDate, Guid customerId, string customerName, Guid branchId, string branchName, IEnumerable<SaleItem> items)
    {
        if (IsCancelled)
            throw new DomainException("Cannot update a cancelled sale.");

        SaleNumber = saleNumber?.Trim() ?? string.Empty;
        SaleDate = saleDate;
        CustomerId = customerId;
        CustomerName = customerName?.Trim() ?? string.Empty;
        BranchId = branchId;
        BranchName = branchName?.Trim() ?? string.Empty;

        _items.Clear();
        _items.AddRange(items ?? Enumerable.Empty<SaleItem>());

        Validate();
        RecalculateTotal();
    }

    public void Cancel()
    {
        IsCancelled = true;
        TotalAmount = 0m;
    }

    public void CancelItem(Guid itemId)
    {
        if (IsCancelled)
            throw new DomainException("Cannot cancel an item from a cancelled sale.");

        var item = _items.FirstOrDefault(x => x.Id == itemId);
        if (item is null)
            throw new DomainException("Sale item was not found.");

        item.Cancel();
        RecalculateTotal();
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(SaleNumber))
            throw new DomainException("Sale number is required.");

        if (CustomerId == Guid.Empty)
            throw new DomainException("Customer id is required.");

        if (string.IsNullOrWhiteSpace(CustomerName))
            throw new DomainException("Customer name is required.");

        if (BranchId == Guid.Empty)
            throw new DomainException("Branch id is required.");

        if (string.IsNullOrWhiteSpace(BranchName))
            throw new DomainException("Branch name is required.");

        if (_items.Count == 0)
            throw new DomainException("A sale must have at least one item.");
    }

    private void RecalculateTotal()
    {
        TotalAmount = _items.Where(x => !x.IsCancelled).Sum(x => x.TotalAmount);
    }
}
