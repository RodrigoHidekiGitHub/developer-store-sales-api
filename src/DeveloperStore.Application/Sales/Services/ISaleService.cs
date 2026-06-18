using DeveloperStore.Application.Sales.DTOs;

namespace DeveloperStore.Application.Sales.Services;

public interface ISaleService
{
    Task<IReadOnlyCollection<SaleResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<SaleResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SaleResponse> CreateAsync(CreateSaleRequest request, CancellationToken cancellationToken = default);
    Task<SaleResponse?> UpdateAsync(Guid id, UpdateSaleRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SaleResponse?> CancelAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SaleResponse?> CancelItemAsync(Guid saleId, Guid itemId, CancellationToken cancellationToken = default);
}
