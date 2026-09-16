using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Products.Commands;

public class AssignSupplierToProductHandler
    : IRequestHandler<AssignSupplierToProductCommand, Product?>
{
    private readonly IProductRepository _productRepository;
    private readonly ISupplierRepository _supplierRepository;

    public AssignSupplierToProductHandler(
        IProductRepository productRepository,
        ISupplierRepository supplierRepository)
    {
        _productRepository = productRepository;
        _supplierRepository = supplierRepository;
    }

    public async Task<Product?> Handle(
        AssignSupplierToProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository
            .GetByIdAsync(command.ProductId,cancellationToken);

        if (product == null)
        {
            return null;
        }

        var supplier = await _supplierRepository
            .GetByIdAsync(command.SupplierId,cancellationToken);

        if (supplier == null)
        {
            return null;
        }

        if (!supplier.IsActive)
        {
            return null;
        }

        try
        {
            product.AssignSupplier(
                supplier.Id,
                supplier.Name);
        }
        catch (InvalidOperationException)
        {
            return null;
        }

        await _productRepository.SaveChangesAsync(cancellationToken);

        return product;
    }
}