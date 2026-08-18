using Microsoft.AspNetCore.Mvc;
using MediatR;
using Warehouse.Application.Suppliers.Commands;
using Warehouse.Application.Suppliers.Queries;
using WarehouseManagement.API.Contracts;

namespace WarehouseManagement.API.Controllers;

//supplier conntroller
[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly IMediator _mediator;

    public SuppliersController(IMediator mediator)
    {
        _mediator = mediator;
    }


    // GET: api/suppliers
    [HttpGet]
    public async Task<IActionResult> GetSuppliers()
    {
        var suppliers = await _mediator.Send(new ListSuppliersQuery());

        return Ok(suppliers);
    }


    // GET: api/suppliers/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetSupplierById(Guid id)
    {
        var supplier = await _mediator.Send(
            new GetSupplierByIdQuery(id));

        if (supplier == null)
        {
            return NotFound();
        }

        return Ok(supplier);
    }


    // POST: api/suppliers
    [HttpPost]
    public async Task<IActionResult> CreateSupplier(
        CreateSupplierRequest request)
    {
        var command = new CreateSupplierCommand(
            request.Name,
            request.Country,
            request.ContactEmail,
            request.PhoneNumber);

        var id = await _mediator.Send(command);

        return Ok(new { id });
    }


    // DELETE: api/suppliers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeactivateSupplier(Guid id)
    {
        var result = await _mediator.Send(
            new DeactivateSupplierCommand(id));

        if (!result)
        {
            return NotFound();
        }

        return Ok();
    }
}