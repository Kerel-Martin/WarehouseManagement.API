using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Commands;

public record AssignSupplierToProductCommand(
    Guid ProductId,
    Guid SupplierId
) : IRequest<Product?>;