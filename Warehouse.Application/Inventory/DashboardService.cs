using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Inventory;

public class DashboardService
{
    private readonly IProductRepository _productRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IStockMovementRepository _stockMovementRepository;
    
    public DashboardService(
        IProductRepository productRepository,
        ISupplierRepository supplierRepository,
        IStockMovementRepository stockMovementRepository)
    {
        _productRepository = productRepository;
        _supplierRepository = supplierRepository;
        _stockMovementRepository = stockMovementRepository;
    }

    public async Task<InventoryDashboardDto> GetDashboardAsync(
        CancellationToken cancellationToken)
    {
        var productsTask = _productRepository.GetAllAsync(
            cancellationToken);

        var suppliersTask = _supplierRepository.GetAllAsync(
            cancellationToken);

        await Task.WhenAll(
            productsTask,
            suppliersTask);

        var todayStockMovementsTask =
            _stockMovementRepository.CountTodayAsync(
                cancellationToken);
        
        var products = await productsTask;
        var suppliers = await suppliersTask;

        var todayStockMovements =
            await todayStockMovementsTask;
        
        var lowStockProducts = products
            .Count(p => p.QuantityInStock < 10 && !p.IsArchived);

        var activeSuppliers = suppliers
            .Count(s => s.IsActive);

        return new InventoryDashboardDto(
            lowStockProducts,
            activeSuppliers,
            todayStockMovements);
    }
}