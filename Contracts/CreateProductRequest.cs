using System.ComponentModel.DataAnnotations;

namespace WarehouseManagement.API.Contracts;

public class CreateProductRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string SKU { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    [Range(0, 1000000)]
    public int QuantityInStock { get; set; }

    [Required]
    [StringLength(100)]
    public string SupplierName { get; set; } = string.Empty;

    public DateTime ExpiryDate { get; set; }
}