using MediatR;

namespace Warehouse.Application.Suppliers.Commands;

public record DeactivateSupplierCommand(Guid Id) : IRequest<bool>;