namespace Warehouse.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string SKU { get; private set; }

    public string Description { get; private set; }

    public decimal Price { get; private set; }

    public int QuantityInStock { get; private set; }

    public string SupplierName { get; private set; }

    public DateTime ExpiryDate { get; private set; }

    public bool IsArchived { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime LastUpdatedAt { get; private set; }

    public Guid? SupplierId { get; private set; }

    private Product()
    {
        Name = string.Empty;
        SKU = string.Empty;
        Description = string.Empty;
        SupplierName = string.Empty;
    }

    public Product(
        string name,
        string sku,
        decimal price,
        int quantityInStock,
        string description,
        string supplierName,
        DateTime expiryDate)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU is required.");

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        if (quantityInStock < 0)
            throw new ArgumentException("Quantity cannot be negative.");

        Id = Guid.NewGuid();
        Name = name;
        SKU = sku;
        Price = price;
        QuantityInStock = quantityInStock;
        Description = description;
        SupplierName = supplierName;
        ExpiryDate = expiryDate;
        IsArchived = false;
        CreatedAt = DateTime.UtcNow;
        LastUpdatedAt = DateTime.UtcNow;
    }

    public void UpdateQuantity(int quantity)
    {
        if (IsArchived)
            throw new InvalidOperationException("Archived products cannot be updated.");

        if (quantity < 0)
            throw new ArgumentException("Quantity cannot be negative.");

        QuantityInStock = quantity;
        LastUpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePrice(decimal price)
    {
        if (IsArchived)
            throw new InvalidOperationException("Archived products cannot be updated.");

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        Price = price;
        LastUpdatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        IsArchived = true;
        LastUpdatedAt = DateTime.UtcNow;
    }

    public void AssignSupplier(Guid supplierId, string supplierName)
    {
        if (IsArchived)
            throw new InvalidOperationException("Archived products cannot be updated.");

        SupplierId = supplierId;
        SupplierName = supplierName;
        LastUpdatedAt = DateTime.UtcNow;
    }
    
    
    
}