using Microsoft.AspNetCore.Mvc;
using MediatR;
using Warehouse.Application.Products.Commands;
using WarehouseManagement.API.Contracts;

namespace WarehouseManagement.API.Controllers;

[ApiController]
[Route("api/stock-adjustments")]
public class StockAdjustmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StockAdjustmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateStockAdjustment(
        [FromBody] CreateStockAdjustmentDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateStockAdjustmentCommand(
            request.ProductId,
            request.QuantityDelta,
            request.Reason,
            request.EffectiveAtUtc);

        var success = await _mediator.Send(
            command,
            cancellationToken);

        if (!success)
        {
            return BadRequest(
                "Product not found, product is archived, or resulting quantity would be negative.");
        }

        return Ok(new
        {
            message = "Stock adjustment applied successfully."
        });
    }
}