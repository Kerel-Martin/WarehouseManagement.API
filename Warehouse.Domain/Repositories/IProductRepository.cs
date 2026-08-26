using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

public interface IProductRepository
    : IRepository<Product>
{
    Task<List<Product>> GetAllAsync(
        CancellationToken cancellationToken);
}