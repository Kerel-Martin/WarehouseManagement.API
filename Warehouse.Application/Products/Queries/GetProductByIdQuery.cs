using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Queries;

public record GetProductByIdQuery(Guid Id) : IRequest<Product?>;