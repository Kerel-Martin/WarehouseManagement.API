using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Suppliers.Queries;

public record GetSupplierByIdQuery(Guid Id) : IRequest<Supplier?>;