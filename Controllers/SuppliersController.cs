using Microsoft.AspNetCore.Mvc;
using WarehouseManagement.API.Contracts;
using WarehouseManagement.API.Models;
using WarehouseManagement.API.Services;

namespace WarehouseManagement.API.Controllers;

//supplier conntroller
[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly SupplierService _supplierService;

    public SuppliersController(SupplierService supplierService)
    {
        _supplierService = supplierService;
    }


    // GET: api/suppliers
    [HttpGet]
    public IActionResult GetSuppliers()
    {
        return Ok(_supplierService.GetAll());
    }


    // GET: api/suppliers/{id}
    [HttpGet("{id}")]
    public IActionResult GetSupplierById(Guid id)
    {
        var supplier = _supplierService.GetById(id);

        if (supplier == null)
        {
            return NotFound();
        }

        return Ok(supplier);
    }


    // POST: api/suppliers
    [HttpPost]
    public IActionResult CreateSupplier(CreateSupplierRequest request)
    {
        var supplier = new Supplier
        {
            Name = request.Name,
            Country = request.Country,
            ContactEmail = request.ContactEmail,
            PhoneNumber = request.PhoneNumber
        };

        var createdSupplier = _supplierService.Create(supplier);

        return Ok(createdSupplier);
    }


    // DELETE: api/suppliers/{id}
    [HttpDelete("{id}")]
    public IActionResult DeactivateSupplier(Guid id)
    {
        var supplier = _supplierService.Deactivate(id);

        if (supplier == null)
        {
            return NotFound();
        }

        return Ok(supplier);
    }
}