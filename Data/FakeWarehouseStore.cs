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
            CreatedAt = DateTime.Now.AddDays(-9),
            LastUpdatedAt = DateTime.Now.AddDays(-9)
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
            CreatedAt = DateTime.Now.AddDays(-8),
            LastUpdatedAt = DateTime.Now.AddDays(-8)
        },

        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Scanner",
            SKU = "SCA-001",
            Description = "Document scanner",
            Price = 180,
            QuantityInStock = 12,
            SupplierName = "Canon",
            ExpiryDate = DateTime.Now.AddYears(4),
            IsArchived = false,
            CreatedAt = DateTime.Now.AddDays(-7),
            LastUpdatedAt = DateTime.Now.AddDays(-7)
        },

        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Printer",
            SKU = "PRI-001",
            Description = "Laser printer",
            Price = 250,
            QuantityInStock = 15,
            SupplierName = "HP",
            ExpiryDate = DateTime.Now.AddYears(4),
            IsArchived = false,
            CreatedAt = DateTime.Now.AddDays(-6),
            LastUpdatedAt = DateTime.Now.AddDays(-6)
        },

        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Monitor",
            SKU = "MON-001",
            Description = "24-inch LED monitor",
            Price = 220,
            QuantityInStock = 18,
            SupplierName = "Samsung",
            ExpiryDate = DateTime.Now.AddYears(5),
            IsArchived = false,
            CreatedAt = DateTime.Now.AddDays(-5),
            LastUpdatedAt = DateTime.Now.AddDays(-5)
        },

        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Webcam",
            SKU = "WEB-001",
            Description = "HD webcam",
            Price = 60,
            QuantityInStock = 40,
            SupplierName = "Logitech",
            ExpiryDate = DateTime.Now.AddYears(3),
            IsArchived = false,
            CreatedAt = DateTime.Now.AddDays(-4),
            LastUpdatedAt = DateTime.Now.AddDays(-4)
        },

        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Headset",
            SKU = "HEA-001",
            Description = "USB headset",
            Price = 75,
            QuantityInStock = 25,
            SupplierName = "HyperX",
            ExpiryDate = DateTime.Now.AddYears(3),
            IsArchived = false,
            CreatedAt = DateTime.Now.AddDays(-3),
            LastUpdatedAt = DateTime.Now.AddDays(-3)
        },

        new Product
        {
            Id = Guid.NewGuid(),
            Name = "External Hard Drive",
            SKU = "HDD-001",
            Description = "1TB external hard drive",
            Price = 95,
            QuantityInStock = 20,
            SupplierName = "Seagate",
            ExpiryDate = DateTime.Now.AddYears(5),
            IsArchived = false,
            CreatedAt = DateTime.Now.AddDays(-2),
            LastUpdatedAt = DateTime.Now.AddDays(-2)
        },

        new Product
        {
            Id = Guid.NewGuid(),
            Name = "USB Flash Drive",
            SKU = "USB-001",
            Description = "64GB USB flash drive",
            Price = 15,
            QuantityInStock = 100,
            SupplierName = "SanDisk",
            ExpiryDate = DateTime.Now.AddYears(5),
            IsArchived = false,
            CreatedAt = DateTime.Now.AddDays(-1),
            LastUpdatedAt = DateTime.Now.AddDays(-1)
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