using MediatR;
using Warehouse.Domain.Repositories;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Commands;

public class UpdateProductPriceHandler
    : IRequestHandler<UpdateProductPriceCommand, Product?>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductPriceHandler(
        IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Product?> Handle(
        UpdateProductPriceCommand command,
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
            product.UpdatePrice(command.Price);
        }
        catch (ArgumentException)
        {
            return null;
        }
        catch (InvalidOperationException)
        {
            return null;
        }

        await _productRepository.SaveChangesAsync(cancellationToken);

        return product;
    }
}