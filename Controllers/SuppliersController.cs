using Microsoft.AspNetCore.Mvc;
using MediatR;
using Warehouse.Application.Suppliers.Commands;
using Warehouse.Application.Suppliers.Queries;
using WarehouseManagement.API.Contracts;

namespace WarehouseManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly IMediator _mediator;

    public SuppliersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetSuppliers(
        CancellationToken cancellationToken = default)
    {
        var suppliers = await _mediator.Send(
            new ListSuppliersQuery(),
            cancellationToken);

        return Ok(suppliers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSupplierById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var supplier = await _mediator.Send(
            new GetSupplierByIdQuery(id),
            cancellationToken);

        if (supplier == null)
        {
            return NotFound();
        }

        return Ok(supplier);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSupplier(
        CreateSupplierRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateSupplierCommand(
            request.Name,
            request.Country,
            request.ContactEmail,
            request.PhoneNumber);

        var id = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(new { id });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeactivateSupplier(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new DeactivateSupplierCommand(id),
            cancellationToken);

        if (!result)
        {
            return NotFound();
        }

        return Ok();
    }
}