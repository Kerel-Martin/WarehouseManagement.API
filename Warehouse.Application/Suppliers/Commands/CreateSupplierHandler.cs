using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Suppliers.Commands;

public class CreateSupplierHandler
    : IRequestHandler<CreateSupplierCommand, Guid>
{
    private readonly ISupplierRepository _repository;

    public CreateSupplierHandler(ISupplierRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateSupplierCommand command,
        CancellationToken cancellationToken)
    {
        var supplier = new Supplier(
            command.Name,
            command.Country,
            command.ContactEmail,
            command.PhoneNumber);

        await _repository.AddAsync(supplier,cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return supplier.Id;
    }
}