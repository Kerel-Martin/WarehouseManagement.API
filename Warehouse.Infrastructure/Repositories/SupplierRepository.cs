using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.Data;

namespace Warehouse.Infrastructure.Repositories;

public class SupplierRepository : ISupplierRepository
{
    public Task<Supplier?> GetByIdAsync(Guid id)
    {
        var supplier = FakeWarehouseStore.Suppliers
            .FirstOrDefault(s => s.Id == id); // .FirstOrDefault: it will pass through all the suppliers until it find the right id or return null

        return Task.FromResult(supplier);
    }

    public Task<List<Supplier>> GetAllAsync()
    {
        return Task.FromResult(FakeWarehouseStore.Suppliers);
    }

    public Task AddAsync(Supplier supplier)
    {
        FakeWarehouseStore.Suppliers.Add(supplier);

        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
    {
        return Task.CompletedTask;
    }
}