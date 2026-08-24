using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Products.Commands;

public class CreateProductHandler
    : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IProductRepository _productRepository;

    public CreateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Guid> Handle(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = new Product(
            command.Name,
            command.SKU,
            command.Price,
            command.QuantityInStock,
            command.Description,
            command.SupplierName,
            command.ExpiryDate
        );

        await _productRepository.AddAsync(product,cancellationToken);

        await _productRepository.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}