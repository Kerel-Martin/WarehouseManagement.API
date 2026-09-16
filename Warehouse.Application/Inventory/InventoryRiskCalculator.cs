using Warehouse.Domain.Entities;

namespace Warehouse.Application.Inventory;

public sealed record ProductRiskDto(
    Guid ProductId,
    string ProductName,
    int RiskScore);

public class InventoryRiskCalculator
{
    public List<ProductRiskDto> Calculate(
        List<Product> products)
    {
        var results = new List<ProductRiskDto>();

        Parallel.ForEach(
            products,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = Environment.ProcessorCount
            },
            product =>
            {
                var score = CalculateRiskScore(product);

                lock (results)
                {
                    results.Add(
                        new ProductRiskDto(
                            product.Id,
                            product.Name,
                            score));
                }
            });

        return results;
    }

    private static int CalculateRiskScore(Product product)
    {
        var score = 0;

        if (product.QuantityInStock <= 5)
        {
            score += 50;
        }
        else if (product.QuantityInStock <= 10)
        {
            score += 25;
        }

        if (product.ExpiryDate <= DateTime.UtcNow.AddMonths(1))
        {
            score += 30;
        }

        if (product.IsArchived)
        {
            score += 20;
        }

        return score;
    }
}