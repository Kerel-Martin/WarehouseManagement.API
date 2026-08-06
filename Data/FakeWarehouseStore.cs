using WarehouseManagement.API.Models;

namespace WarehouseManagement.API.Data;

public static class FakeWarehouseStore
{
    public static List<Product> Products { get; set; } = new()
    {
        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Laptop",
            SKU = "LAP-001",
            Description = "Business laptop",
            Price = 1200,
            QuantityInStock = 10,
            SupplierName = "Dell",
            ExpiryDate = DateTime.Now.AddYears(3),
            IsArchived = false,
            CreatedAt = DateTime.Now.AddDays(-10),
            LastUpdatedAt = DateTime.Now.AddDays(-10)
        },

        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Mouse",
            SKU = "MOU-001",
            Description = "Wireless mouse",
            Price = 25,
            QuantityInStock = 50,
            SupplierName = "Logitech",
            ExpiryDate = DateTime.Now.AddYears(2),
            IsArchived = false,
            CreatedAt = DateTime.Now.AddDays(-8),
            LastUpdatedAt = DateTime.Now.AddDays(-8)
        },

        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Keyboard",
            SKU = "KEY-001",
            Description = "Mechanical keyboard",
            Price = 80,
            QuantityInStock = 30,
            SupplierName = "Logitech",
            ExpiryDate = DateTime.Now.AddYears(2),
            IsArchived = false,
            CreatedAt = DateTime.Now.AddDays(-5),
            LastUpdatedAt = DateTime.Now.AddDays(-5)
        }
    };

    public static List<ProductImage> Images { get; set; } = new();

    public static List<Supplier> Suppliers { get; set; } = new()

{
    new Supplier
    {
        Id = Guid.NewGuid(),
        Name = "Dell",
        Country = "USA",
        ContactEmail = "contact@dell.com",
        PhoneNumber = "+1 111111",
        IsActive = true
    },

    new Supplier
    {
        Id = Guid.NewGuid(),
        Name = "Logitech",
        Country = "Switzerland",
        ContactEmail = "contact@logitech.com",
        PhoneNumber = "+41 222222",
        IsActive = true
    }
};
}