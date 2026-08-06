using WarehouseManagement.API.Data;
using WarehouseManagement.API.Models;

namespace WarehouseManagement.API.Services;

using WarehouseManagement.API.Contracts;
public class ProductService
{
    public List<Product> GetAllProducts(bool onlyAvailable)
    {
        var products = FakeWarehouseStore.Products.AsEnumerable();

        if (onlyAvailable)
        {
            products = products.Where(p => p.QuantityInStock > 0);
        }

        return products
            .OrderByDescending(p => p.CreatedAt)
            .ToList();
    }
    public Product? GetProductById(Guid id)
{
    return FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == id);
}

public List<Product> SearchProducts(string? name, string? supplier)
{
    var products = FakeWarehouseStore.Products.AsEnumerable();

    if (!string.IsNullOrWhiteSpace(name))
    {
        products = products.Where(p =>
            p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
    }

    if (!string.IsNullOrWhiteSpace(supplier))
    {
        products = products.Where(p =>
            p.SupplierName.Contains(supplier, StringComparison.OrdinalIgnoreCase));
    }

    return products.ToList();
}

public Product CreateProduct(CreateProductRequest request)
{
    var product = new Product
    {
        Id = Guid.NewGuid(),
        Name = request.Name,
        SKU = request.SKU,
        Description = request.Description,
        Price = request.Price,
        QuantityInStock = request.QuantityInStock,
        SupplierName = request.SupplierName,
        ExpiryDate = request.ExpiryDate,
        IsArchived = false,
        CreatedAt = DateTime.Now,
        LastUpdatedAt = DateTime.Now
    };

    FakeWarehouseStore.Products.Add(product);

    return product;
}

public Product? UpdateQuantity(Guid id, int quantity)
{
    var product = FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == id);

    if (product == null)
    {
        return null;
    }

    product.QuantityInStock = quantity;
    product.LastUpdatedAt = DateTime.Now;

    return product;
}

public Product? UpdatePrice(Guid id, decimal price)
{
    var product = FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == id);

    if (product == null)
    {
        return null;
    }

    var oldPrice = product.Price;

    product.Price = price;
    product.LastUpdatedAt = DateTime.Now;

    Console.WriteLine(
        $"Price updated for {product.Name}: {oldPrice} -> {price}"
    );

    return product;
}

public ProductImage AddProductImage(Guid productId, string fileName, string filePath)
{
    return new ProductImage
    {
        ProductId = productId,
        FileName = fileName,
        FilePath = filePath
    };
}

public Product? ArchiveProduct(Guid id)
{
    var product = FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == id);

    if (product == null)
    {
        return null;
    }

    product.IsArchived = true;
    product.LastUpdatedAt = DateTime.Now;

    return product;
}

public Product? AssignSupplier(Guid productId, Guid supplierId)
{
    var product = FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == productId);

    if (product == null)
    {
        return null;
    }

    if (product.IsArchived)
    {
        return null;
    }

    var supplier = FakeWarehouseStore.Suppliers
        .FirstOrDefault(s => s.Id == supplierId);

    if (supplier == null)
    {
        return null;
    }

    product.SupplierId = supplierId;

    return product;
}


}