using MediatR;

namespace Warehouse.Application.Products.Commands;

public sealed record CreateStockAdjustmentCommand(
    Guid ProductId,
    int QuantityDelta,
    string Reason,
    DateTime EffectiveAtUtc) : IRequest<bool>;