using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

public interface IStockMovementRepository
{
    Task AddAsync(
        StockMovement movement,
        CancellationToken cancellationToken);

    Task<int> CountTodayAsync(
        CancellationToken cancellationToken);
}