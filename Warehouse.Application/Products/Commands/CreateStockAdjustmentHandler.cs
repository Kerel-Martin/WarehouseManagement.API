using MediatR;
using Warehouse.Domain.Repositories;

using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Commands;

public sealed class CreateStockAdjustmentHandler
    : IRequestHandler<CreateStockAdjustmentCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly IStockMovementRepository _stockMovementRepository;
    
    public CreateStockAdjustmentHandler(
        IProductRepository productRepository,
        IStockMovementRepository stockMovementRepository)
    {
        _productRepository = productRepository;
        _stockMovementRepository = stockMovementRepository;
    }

    public async Task<bool> Handle(
        CreateStockAdjustmentCommand command,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(
            command.ProductId,
            cancellationToken);

        if (product == null || product.IsArchived)
        {
            return false;
        }

        var newQuantity =
            product.QuantityInStock + command.QuantityDelta;

        if (newQuantity < 0)
        {
            return false;
        }

        product.UpdateQuantity(newQuantity);
        await _stockMovementRepository.AddAsync(
            new StockMovement(
                command.ProductId,
                command.QuantityDelta,
                command.Reason,
                command.EffectiveAtUtc),
            cancellationToken);
        
        
        await _productRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}