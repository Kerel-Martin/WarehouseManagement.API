using WarehouseManagement.API.Data;
using WarehouseManagement.API.Models;

namespace WarehouseManagement.API.Services;

public class SupplierService
{
    public List<Supplier> GetAll()
    {
        return FakeWarehouseStore.Suppliers;
    }

    public Supplier? GetById(Guid id)
    {
        return FakeWarehouseStore.Suppliers
            .FirstOrDefault(s => s.Id == id);
    }

    public Supplier Create(Supplier supplier)
    {
        supplier.Id = Guid.NewGuid();
        supplier.IsActive = true;

        FakeWarehouseStore.Suppliers.Add(supplier);

        return supplier;
    }

    public Supplier? Deactivate(Guid id)
    {
        var supplier = FakeWarehouseStore.Suppliers
            .FirstOrDefault(s => s.Id == id);

        if (supplier == null)
        {
            return null;
        }

        supplier.IsActive = false;

        return supplier;
    }
}