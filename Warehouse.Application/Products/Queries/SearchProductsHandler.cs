using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Products.Queries;

public class SearchProductsHandler
    : IRequestHandler<SearchProductsQuery, List<Product>>
{
    private readonly IProductRepository _productRepository;

    public SearchProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> Handle(
        SearchProductsQuery query,
        CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(query.Name))
        {
            products = products
                .Where(p => p.Name.Contains(
                    query.Name,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(query.Supplier))
        {
            products = products
                .Where(p => p.SupplierName.Contains(
                    query.Supplier,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return products;
    }
}