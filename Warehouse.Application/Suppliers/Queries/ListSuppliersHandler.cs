using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Suppliers.Queries;

public class ListSuppliersHandler
    : IRequestHandler<ListSuppliersQuery, List<Supplier>>
{
    private readonly ISupplierRepository _repository;

    public ListSuppliersHandler(ISupplierRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Supplier>> Handle(
        ListSuppliersQuery query,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}