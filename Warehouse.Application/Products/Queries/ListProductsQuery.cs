using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Queries;

public record ListProductsQuery(bool OnlyAvailable = false)
    : IRequest<List<Product>>;