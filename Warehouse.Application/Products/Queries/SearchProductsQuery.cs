using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Queries;

public record SearchProductsQuery(
    string? Name,
    string? Supplier
) : IRequest<List<Product>>;