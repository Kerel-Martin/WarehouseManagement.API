using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Commands;

public record UpdateProductPriceCommand(
    Guid ProductId,
    decimal Price
) : IRequest<Product?>;