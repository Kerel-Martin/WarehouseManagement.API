using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Suppliers.Queries;

public class GetSupplierByIdHandler
    : IRequestHandler<GetSupplierByIdQuery, Supplier?>
{
    private readonly ISupplierRepository _repository;

    public GetSupplierByIdHandler(ISupplierRepository repository)
    {
        _repository = repository;
    }

    public async Task<Supplier?> Handle(
        GetSupplierByIdQuery query,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(query.Id,cancellationToken);
    }
}