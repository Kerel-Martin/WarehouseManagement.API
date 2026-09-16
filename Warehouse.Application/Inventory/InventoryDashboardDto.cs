namespace Warehouse.Application.Inventory;

public record InventoryDashboardDto(
    int LowStockProducts,
    int ActiveSuppliers,
    int TodayStockMovements
);