using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Commands;

public record UpdateProductQuantityCommand(
    Guid ProductId,
    int QuantityInStock
) : IRequest<Product?>;