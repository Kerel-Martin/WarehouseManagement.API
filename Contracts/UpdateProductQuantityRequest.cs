using System.ComponentModel.DataAnnotations;

namespace WarehouseManagement.API.Contracts;

public class UpdateProductQuantityRequest
{
    [Range(0, 1000000)]
    public int QuantityInStock { get; set; }
}