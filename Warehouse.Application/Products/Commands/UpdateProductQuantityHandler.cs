using MediatR;
using Warehouse.Domain.Repositories;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Commands;

public class UpdateProductQuantityHandler
    : IRequestHandler<UpdateProductQuantityCommand, Product?>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductQuantityHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Product?> Handle(
        UpdateProductQuantityCommand command,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository
            .GetByIdAsync(command.ProductId,cancellationToken);

        if (product == null)
        {
            return null;
        }

        try
        {
            product.UpdateQuantity(command.QuantityInStock);
        }
        catch (InvalidOperationException)
        {
            return null;
        }

        await _productRepository.SaveChangesAsync(cancellationToken);

        return product;
    }
}