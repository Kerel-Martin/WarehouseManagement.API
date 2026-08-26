using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.Data;

namespace Warehouse.Infrastructure.Repositories;

public class StockMovementRepository : IStockMovementRepository
{
    public Task AddAsync(
        StockMovement movement,
        CancellationToken cancellationToken)
    {
        FakeWarehouseStore.StockMovements.Add(movement);

        return Task.CompletedTask;
    }

    public Task<int> CountTodayAsync(
        CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;

        var count = FakeWarehouseStore.StockMovements.Count(
            movement => movement.EffectiveAtUtc.Date == today);

        return Task.FromResult(count);
    }
}