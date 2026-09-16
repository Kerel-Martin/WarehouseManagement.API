using MediatR;
using Warehouse.Domain.Repositories;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Commands;

public class ArchiveProductHandler
    : IRequestHandler<ArchiveProductCommand, Product?>
{
    private readonly IProductRepository _productRepository;

    public ArchiveProductHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Product?> Handle(
        ArchiveProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository
            .GetByIdAsync(command.ProductId,cancellationToken);

        if (product == null)
        {
            return null;
        }

        product.Archive();

        await _productRepository.SaveChangesAsync(cancellationToken);

        return product;
    }
}