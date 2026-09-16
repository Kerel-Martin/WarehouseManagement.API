using Microsoft.AspNetCore.Mvc;
using Warehouse.Application.Inventory;
using Warehouse.Domain.Repositories;

namespace WarehouseManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly DashboardService _dashboardService;
    private readonly IProductRepository _productRepository;
    private readonly InventoryRiskCalculator _riskCalculator;

    public InventoryController(
        DashboardService dashboardService,
        IProductRepository productRepository,
        InventoryRiskCalculator riskCalculator)
    {
        _dashboardService = dashboardService;
        _productRepository = productRepository;
        _riskCalculator = riskCalculator;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(
        CancellationToken cancellationToken)
    {
        var dashboard = await _dashboardService.GetDashboardAsync(
            cancellationToken);

        return Ok(dashboard);
    }

    [HttpGet("risk-scores")]
    public async Task<IActionResult> GetRiskScores(
        CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(
            cancellationToken);

        var riskScores = _riskCalculator.Calculate(products);

        return Ok(riskScores);
    }
}