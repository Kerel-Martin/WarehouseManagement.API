using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

public interface ISupplierRepository
{
    Task<Supplier?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<List<Supplier>> GetAllAsync(
        CancellationToken cancellationToken);

    Task AddAsync(
        Supplier supplier,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}