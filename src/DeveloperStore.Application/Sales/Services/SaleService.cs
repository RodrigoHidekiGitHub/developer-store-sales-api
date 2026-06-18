using DeveloperStore.Application.Sales.DTOs;
using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Sales;
using Microsoft.Extensions.Logging;

namespace DeveloperStore.Application.Sales.Services;

public sealed class SaleService : ISaleService
{
    private readonly ISaleRepository _repository;
    private readonly ILogger<SaleService> _logger;

    public SaleService(ISaleRepository repository, ILogger<SaleService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<SaleResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var sales = await _repository.GetAllAsync(cancellationToken);
        return sales.Select(ToResponse).ToArray();
    }

    public async Task<SaleResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await _repository.GetByIdAsync(id, cancellationToken);
        return sale is null ? null : ToResponse(sale);
    }

    public async Task<SaleResponse> CreateAsync(CreateSaleRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetBySaleNumberAsync(request.SaleNumber, cancellationToken);
        if (existing is not null)
            throw new DomainException("Sale number already exists.");

        var sale = new Sale(
            request.SaleNumber,
            request.SaleDate,
            request.CustomerId,
            request.CustomerName,
            request.BranchId,
            request.BranchName,
            request.Items.Select(ToDomainItem));

        await _repository.AddAsync(sale, cancellationToken);
        _logger.LogInformation("Domain Event: SaleCreated - SaleId: {SaleId}", sale.Id);

        return ToResponse(sale);
    }

    public async Task<SaleResponse?> UpdateAsync(Guid id, UpdateSaleRequest request, CancellationToken cancellationToken = default)
    {
        var sale = await _repository.GetByIdAsync(id, cancellationToken);
        if (sale is null)
            return null;

        sale.Update(
            request.SaleNumber,
            request.SaleDate,
            request.CustomerId,
            request.CustomerName,
            request.BranchId,
            request.BranchName,
            request.Items.Select(ToDomainItem));

        await _repository.UpdateAsync(sale, cancellationToken);
        _logger.LogInformation("Domain Event: SaleModified - SaleId: {SaleId}", sale.Id);

        return ToResponse(sale);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await _repository.GetByIdAsync(id, cancellationToken);
        if (sale is null)
            return false;

        await _repository.DeleteAsync(id, cancellationToken);
        return true;
    }

    public async Task<SaleResponse?> CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await _repository.GetByIdAsync(id, cancellationToken);
        if (sale is null)
            return null;

        sale.Cancel();
        await _repository.UpdateAsync(sale, cancellationToken);
        _logger.LogInformation("Domain Event: SaleCancelled - SaleId: {SaleId}", sale.Id);

        return ToResponse(sale);
    }

    public async Task<SaleResponse?> CancelItemAsync(Guid saleId, Guid itemId, CancellationToken cancellationToken = default)
    {
        var sale = await _repository.GetByIdAsync(saleId, cancellationToken);
        if (sale is null)
            return null;

        sale.CancelItem(itemId);
        await _repository.UpdateAsync(sale, cancellationToken);
        _logger.LogInformation("Domain Event: ItemCancelled - SaleId: {SaleId} - ItemId: {ItemId}", sale.Id, itemId);

        return ToResponse(sale);
    }

    private static SaleItem ToDomainItem(CreateSaleItemRequest item)
    {
        return new SaleItem(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice);
    }

    private static SaleResponse ToResponse(Sale sale)
    {
        return new SaleResponse(
            sale.Id,
            sale.SaleNumber,
            sale.SaleDate,
            sale.CustomerId,
            sale.CustomerName,
            sale.BranchId,
            sale.BranchName,
            sale.TotalAmount,
            sale.IsCancelled,
            sale.Items.Select(item => new SaleItemResponse(
                item.Id,
                item.ProductId,
                item.ProductName,
                item.Quantity,
                item.UnitPrice,
                item.DiscountPercentage,
                item.DiscountAmount,
                item.TotalAmount,
                item.IsCancelled)).ToArray());
    }
}
