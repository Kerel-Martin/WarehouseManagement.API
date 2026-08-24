using System.ComponentModel.DataAnnotations;

namespace WarehouseManagement.API.Contracts;

public class UpdateProductPriceRequest
{
    [Range(0.01, 1000000)]
    public decimal Price { get; set; }
}