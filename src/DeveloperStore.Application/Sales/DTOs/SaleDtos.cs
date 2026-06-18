namespace DeveloperStore.Application.Sales.DTOs;

public sealed record CreateSaleRequest(
    string SaleNumber,
    DateTime SaleDate,
    Guid CustomerId,
    string CustomerName,
    Guid BranchId,
    string BranchName,
    IReadOnlyCollection<CreateSaleItemRequest> Items);

public sealed record UpdateSaleRequest(
    string SaleNumber,
    DateTime SaleDate,
    Guid CustomerId,
    string CustomerName,
    Guid BranchId,
    string BranchName,
    IReadOnlyCollection<CreateSaleItemRequest> Items);

public sealed record SaleResponse(
    Guid Id,
    string SaleNumber,
    DateTime SaleDate,
    Guid CustomerId,
    string CustomerName,
    Guid BranchId,
    string BranchName,
    decimal TotalAmount,
    bool IsCancelled,
    IReadOnlyCollection<SaleItemResponse> Items);
