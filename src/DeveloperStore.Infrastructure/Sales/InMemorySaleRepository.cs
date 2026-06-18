using System.Collections.Concurrent;
using DeveloperStore.Domain.Sales;

namespace DeveloperStore.Infrastructure.Sales;

public sealed class InMemorySaleRepository : ISaleRepository
{
    private readonly ConcurrentDictionary<Guid, Sale> _sales = new();

    public Task<IReadOnlyCollection<Sale>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<Sale> result = _sales.Values.OrderByDescending(x => x.SaleDate).ToArray();
        return Task.FromResult(result);
    }

    public Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _sales.TryGetValue(id, out var sale);
        return Task.FromResult(sale);
    }

    public Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default)
    {
        var sale = _sales.Values.FirstOrDefault(x => string.Equals(x.SaleNumber, saleNumber, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(sale);
    }

    public Task AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _sales.TryAdd(sale.Id, sale);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _sales[sale.Id] = sale;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _sales.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}
