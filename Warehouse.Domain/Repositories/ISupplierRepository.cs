using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

public interface ISupplierRepository
{
    Task<Supplier?> GetByIdAsync(Guid id);

    Task<List<Supplier>> GetAllAsync();

    Task AddAsync(Supplier supplier);

    Task SaveChangesAsync();
}