using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id);

    Task<List<Product>> GetAllAsync();

    Task AddAsync(Product product);

    Task SaveChangesAsync();
}