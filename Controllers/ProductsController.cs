using Microsoft.AspNetCore.Mvc;
using WarehouseManagement.API.Services;

namespace WarehouseManagement.API.Controllers;

using WarehouseManagement.API.Contracts;


using WarehouseManagement.API.Data;
using Microsoft.AspNetCore.Http;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public IActionResult GetAllProducts([FromQuery] bool onlyAvailable = false)
    {
        var products = _productService.GetAllProducts(onlyAvailable);

        return Ok(products);
    }


[HttpGet("search")]
public IActionResult SearchProducts(
    [FromQuery] string? name,
    [FromQuery] string? supplier)
{
    if (string.IsNullOrWhiteSpace(name) &&
        string.IsNullOrWhiteSpace(supplier))
    {
        return BadRequest("At least one search parameter is required.");
    }

    var products = _productService.SearchProducts(name, supplier);

    return Ok(products);
}


    [HttpGet("{id}")]
public IActionResult GetProductById([FromRoute] Guid id)
{
    var product = _productService.GetProductById(id);

    if (product == null)
    {
        return NotFound();
    }

    return Ok(product);
}


[HttpPost]
public IActionResult CreateProduct([FromBody] CreateProductRequest request)
{
    var product = _productService.CreateProduct(request);

    return CreatedAtAction(
        nameof(GetProductById),
        new { id = product.Id },
        product);
}

[HttpPost("{id}/quantity")]
public IActionResult UpdateQuantity(
    [FromRoute] Guid id,
    [FromBody] UpdateProductQuantityRequest request)
{
    if (request.QuantityInStock < 0)
    {
        return BadRequest("Quantity cannot be negative.");
    }

    var product = _productService.UpdateQuantity(
        id,
        request.QuantityInStock);

    if (product == null)
    {
        return NotFound();
    }

    return Ok(product);
}

[HttpPost("{id}/price")]
public IActionResult UpdatePrice(
    [FromRoute] Guid id,
    [FromBody] UpdateProductPriceRequest request)
{
    if (request.Price <= 0)
    {
        return BadRequest("Price must be greater than zero.");
    }

    var product = _productService.UpdatePrice(
        id,
        request.Price);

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
    IFormFile image)
{
    var product = _productService.GetProductById(id);

    if (product == null)
    {
        return NotFound();
    }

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

    var folderPath = Path.Combine(
        Directory.GetCurrentDirectory(),
        "wwwroot/uploads");

    var filePath = Path.Combine(folderPath, fileName);

    using (var stream = new FileStream(filePath, FileMode.Create))
    {
        await image.CopyToAsync(stream);
    }

    var productImage = _productService.AddProductImage(
        id,
        fileName,
        "/uploads/" + fileName);

    FakeWarehouseStore.Images.Add(productImage);

    return Ok(productImage);
}

[HttpDelete("{id}")]
public IActionResult DeleteProduct([FromRoute] Guid id)
{
    var product = _productService.ArchiveProduct(id);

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
public IActionResult AssignSupplier(
    [FromRoute] Guid id,
    [FromRoute] Guid supplierId)
{
    var product = _productService.AssignSupplier(id, supplierId);

    if (product == null)
    {
        return NotFound("Product not found, supplier not found, or product is archived.");
    }

    return Ok(product);
}

}