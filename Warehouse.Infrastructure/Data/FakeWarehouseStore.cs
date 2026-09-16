using Warehouse.Domain.Entities;

namespace Warehouse.Infrastructure.Data;

public static class FakeWarehouseStore
{
    public static List<Product> Products { get; set; } = new()
    {
        new Product(
            "Laptop",
            "LAP-001",
            1200,
            10,
            "Business laptop",
            "Dell",
            DateTime.Now.AddYears(3)
        ),

        new Product(
            "Mouse",
            "MOU-001",
            25,
            50,
            "Wireless mouse",
            "Logitech",
            DateTime.Now.AddYears(2)
        ),

        new Product(
            "Keyboard",
            "KEY-001",
            80,
            30,
            "Mechanical keyboard",
            "Logitech",
            DateTime.Now.AddYears(2)
        ),

        new Product(
            "Scanner",
            "SCA-001",
            180,
            12,
            "Document scanner",
            "Canon",
            DateTime.Now.AddYears(4)
        ),

        new Product(
            "Printer",
            "PRI-001",
            250,
            15,
            "Laser printer",
            "HP",
            DateTime.Now.AddYears(4)
        ),

        new Product(
            "Monitor",
            "MON-001",
            220,
            18,
            "24-inch LED monitor",
            "Samsung",
            DateTime.Now.AddYears(5)
        ),

        new Product(
            "Webcam",
            "WEB-001",
            60,
            40,
            "HD webcam",
            "Logitech",
            DateTime.Now.AddYears(3)
        ),

        new Product(
            "Headset",
            "HEA-001",
            75,
            25,
            "USB headset",
            "HyperX",
            DateTime.Now.AddYears(3)
        ),

        new Product(
            "External Hard Drive",
            "HDD-001",
            95,
            20,
            "1TB external hard drive",
            "Seagate",
            DateTime.Now.AddYears(5)
        ),

        new Product(
            "USB Flash Drive",
            "USB-001",
            15,
            100,
            "64GB USB flash drive",
            "SanDisk",
            DateTime.Now.AddYears(5)
        )
    };

    public static List<Supplier> Suppliers { get; set; } = new()
    {
        new Supplier(
            "Dell",
            "USA",
            "contact@dell.com",
            "+1 111111"),

        new Supplier(
            "Logitech",
            "Switzerland",
            "contact@logitech.com",
            "+41 222222"),

        new Supplier(
            "Canon",
            "Japan",
            "contact@canon.com",
            "+81 333333"),

        new Supplier(
            "HP",
            "USA",
            "contact@hp.com",
            "+1 444444"),

        new Supplier(
            "Samsung",
            "South Korea",
            "contact@samsung.com",
            "+82 555555"),

        new Supplier(
            "HyperX",
            "USA",
            "contact@hyperx.com",
            "+1 666666"),

        new Supplier(
            "Seagate",
            "USA",
            "contact@seagate.com",
            "+1 777777"),

        new Supplier(
            "SanDisk",
            "USA",
            "contact@sandisk.com",
            "+1 888888")
    };
    public static List<StockMovement> StockMovements { get; set; } = new();
}