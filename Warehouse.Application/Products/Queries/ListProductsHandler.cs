using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Products.Queries;

public class ListProductsHandler
    : IRequestHandler<ListProductsQuery, List<Product>>
{
    private readonly IProductRepository _productRepository;

    public ListProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> Handle(
        ListProductsQuery query,
        CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(
            cancellationToken);

        if (query.OnlyAvailable)
        {
            products = products
                .Where(p => p.QuantityInStock > 0 && !p.IsArchived)
                .ToList();
        }

        return products;
    }
}