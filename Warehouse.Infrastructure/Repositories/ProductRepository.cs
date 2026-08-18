using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.Data;

namespace Warehouse.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    public Task<Product?> GetByIdAsync(Guid id)
    {
        var product = FakeWarehouseStore.Products
            .FirstOrDefault(p => p.Id == id);

        return Task.FromResult(product);
    }

    public Task<List<Product>> GetAllAsync()
    {
        return Task.FromResult(FakeWarehouseStore.Products);
    }

    public Task AddAsync(Product product)
    {
        FakeWarehouseStore.Products.Add(product);

        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
    {
        return Task.CompletedTask;
    }
}