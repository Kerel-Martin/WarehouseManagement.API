using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

public interface ISupplierRepository
    : IRepository<Supplier>
{
    Task<List<Supplier>> GetAllAsync(
        CancellationToken cancellationToken);
}