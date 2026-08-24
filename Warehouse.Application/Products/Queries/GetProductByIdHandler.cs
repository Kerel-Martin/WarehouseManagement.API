using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Products.Queries;

public class GetProductByIdHandler
    : IRequestHandler<GetProductByIdQuery, Product?>
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    public async Task<Product?> Handle(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        return await _productRepository.GetByIdAsync(
            query.Id,
            cancellationToken);
    }
}