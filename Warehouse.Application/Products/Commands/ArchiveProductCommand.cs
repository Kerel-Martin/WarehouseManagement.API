using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Commands;

public record ArchiveProductCommand(
    Guid ProductId
) : IRequest<Product?>;