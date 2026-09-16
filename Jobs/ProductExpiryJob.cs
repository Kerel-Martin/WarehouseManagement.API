using Warehouse.Domain.Repositories;

namespace WarehouseManagement.API.Jobs;

public class ProductExpiryJob
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<ProductExpiryJob> _logger;

    public ProductExpiryJob(
        IProductRepository productRepository,
        ILogger<ProductExpiryJob> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task CheckExpiringProducts()
    {
        var products = await _productRepository.GetAllAsync(
            CancellationToken.None);

        var today = DateTime.UtcNow.Date;
        var limitDate = today.AddDays(30);

        var expiringProducts = products
            .Where(p =>
                !p.IsArchived &&
                p.ExpiryDate.Date <= limitDate)
            .ToList();

        _logger.LogInformation(
            "Product expiry check completed. Found {Count} expired or expiring products.",
            expiringProducts.Count);

        foreach (var product in expiringProducts)
        {
            _logger.LogInformation(
                "Product {ProductName} expires on {ExpiryDate}.",
                product.Name,
                product.ExpiryDate);
        }
    }
}