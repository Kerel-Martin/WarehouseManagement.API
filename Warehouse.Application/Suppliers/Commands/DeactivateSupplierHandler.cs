using MediatR;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Suppliers.Commands;

public class DeactivateSupplierHandler
    : IRequestHandler<DeactivateSupplierCommand, bool>
{
    private readonly ISupplierRepository _repository;

    public DeactivateSupplierHandler(ISupplierRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeactivateSupplierCommand command,
        CancellationToken cancellationToken)
    {
        var supplier = await _repository.GetByIdAsync(command.Id,cancellationToken);

        if (supplier == null)
            return false;

        supplier.Deactivate();

        await _repository.SaveChangesAsync(cancellationToken);

        return true;
    }
}