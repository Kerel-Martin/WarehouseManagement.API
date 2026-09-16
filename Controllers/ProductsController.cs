using Microsoft.AspNetCore.Mvc;


using MediatR;
using Warehouse.Application.Products.Commands;
using Warehouse.Application.Products.Queries;
using WarehouseManagement.API.Contracts;

using System.Globalization;

using Microsoft.Extensions.Localization;
using WarehouseManagement.API;



namespace WarehouseManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{

    private readonly IMediator _mediator;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public ProductsController(
        IMediator mediator,
        IStringLocalizer<SharedResources> localizer)
    {
        _mediator = mediator;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProducts(
        [FromQuery] bool onlyAvailable = false,
        CancellationToken cancellationToken = default)
    {
        var query = new ListProductsQuery(onlyAvailable);

        var products = await _mediator.Send(query, cancellationToken);

        return Ok(products);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchProducts(
        [FromQuery] string? name,
        [FromQuery] string? supplier,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name) &&
            string.IsNullOrWhiteSpace(supplier))
        {
            return BadRequest("At least one search parameter is required.");
        }

        var query = new SearchProductsQuery(name, supplier);

        var products = await _mediator.Send(query, cancellationToken);

        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new GetProductByIdQuery(id);

        var product = await _mediator.Send(query, cancellationToken);

        if (product == null)
        {
            return NotFound(_localizer["ProductNotFound"]);
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateProductCommand(
            request.Name,
            request.SKU,
            request.Description,
            request.Price,
            request.QuantityInStock,
            request.SupplierName,
            request.ExpiryDate
        );

        var id = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetProductById),
            new { id },
            new { id });
    }

    [HttpPost("{id}/quantity")]
    public async Task<IActionResult> UpdateQuantity(
        [FromRoute] Guid id,
        [FromBody] UpdateProductQuantityRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.QuantityInStock < 0)
        {
            return BadRequest("Quantity cannot be negative.");
        }

        var command = new UpdateProductQuantityCommand(
            id,
            request.QuantityInStock);

        var product = await _mediator.Send(command, cancellationToken);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost("{id}/price")]
    public async Task<IActionResult> UpdatePrice(
        [FromRoute] Guid id,
        [FromBody] UpdateProductPriceRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Price <= 0)
        {
            return BadRequest("Price must be greater than zero.");
        }

        var command = new UpdateProductPriceCommand(
            id,
            request.Price);

        var product = await _mediator.Send(command, cancellationToken);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost("{id}/image")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadImage(
        [FromRoute] Guid id,
        IFormFile image,
        CancellationToken cancellationToken = default)
    {
        if (image == null || image.Length == 0)
        {
            return BadRequest("No image uploaded.");
        }

        var extension = Path.GetExtension(image.FileName).ToLower();

        if (extension != ".jpg" && extension != ".png")
        {
            return BadRequest("Only JPG and PNG files are allowed.");
        }

        if (image.Length > 2 * 1024 * 1024)
        {
            return BadRequest("Maximum file size is 2 MB.");
        }

        var fileName = Guid.NewGuid() + extension;

        var command = new UploadProductImageCommand(
            id,
            fileName,
            image.OpenReadStream());

        var productImage = await _mediator.Send(
            command,
            cancellationToken);

        if (productImage == null)
        {
            return NotFound(
                "Product not found or product is archived.");
        }

        return Ok(productImage);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var command = new ArchiveProductCommand(id);

        var product = await _mediator.Send(
            command,
            cancellationToken);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpGet("server-time")]
    public IActionResult GetServerTime(
        [FromHeader(Name = "Accept-Language")] string? language)
    {
        if (string.IsNullOrEmpty(language))
        {
            language = "en-US";
        }

        string formattedDate;

        try
        {
            var culture = new System.Globalization.CultureInfo(language);

            formattedDate = DateTime.Now.ToString(
                "F",
                culture);
        }
        catch
        {
            formattedDate = DateTime.Now.ToString(
                "F",
                new System.Globalization.CultureInfo("en-US"));
        }

        return Ok(new
        {
            serverTime = formattedDate,
            language = language
        });
    }

    [HttpPost("{id}/assign-supplier/{supplierId}")]
    public async Task<IActionResult> AssignSupplier(
        [FromRoute] Guid id,
        [FromRoute] Guid supplierId,
        CancellationToken cancellationToken = default)
    {
        var product = await _mediator.Send(
            new AssignSupplierToProductCommand(id, supplierId),
            cancellationToken);

        if (product == null)
        {
            return NotFound(
                "Product not found, supplier not found, or product is archived.");
        }

        return Ok(product);
    }
    
    [HttpGet("culture")]
    public IActionResult GetCulture()
    {
        return Ok(new
        {
            Culture = CultureInfo.CurrentCulture.Name,
            UICulture = CultureInfo.CurrentUICulture.Name
        });
    }
    
}