using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Suppliers.Queries;

public record ListSuppliersQuery : IRequest<List<Supplier>>;