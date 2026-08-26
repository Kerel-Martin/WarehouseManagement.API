namespace Warehouse.Domain.Repositories;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync( // T must be a reference type, which Product and Supplier are.
        Guid id,
        CancellationToken cancellationToken);

    Task AddAsync(
        T entity,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}