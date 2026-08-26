using Microsoft.AspNetCore.Mvc;
using Warehouse.Domain.Common;
using WarehouseManagement.API.Validation;

namespace WarehouseManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MetadataController : ControllerBase
{
    [HttpGet("validation/{dtoName}")]
    public IActionResult GetValidationMetadata(string dtoName)
    {
        var type = ValidationDtoRegistry.Find(dtoName);

        if (type is null)
        {
            throw new NotFoundException("DTO", dtoName);
        }

        var metadata = type.GetProperties()
            .Select(property => new
            {
                property.Name,
                Attributes = property.GetCustomAttributes(true)
                    .Select(attribute => attribute.GetType().Name)
                    .Select(attribute => attribute.GetType().Name)
            });

        return Ok(metadata);
    }
}