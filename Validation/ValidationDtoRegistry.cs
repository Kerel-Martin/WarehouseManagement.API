using WarehouseManagement.API.Contracts;

namespace WarehouseManagement.API.Validation;

public static class ValidationDtoRegistry
{
    private static readonly Dictionary<string, Type> AllowedDtos =
        new()
        {
            [nameof(CreateProductRequest)] = typeof(CreateProductRequest),
            [nameof(CreateSupplierRequest)] = typeof(CreateSupplierRequest),
            [nameof(CreateStockAdjustmentDto)] = typeof(CreateStockAdjustmentDto)
        };

    public static Type? Find(string dtoName)
    {
        AllowedDtos.TryGetValue(dtoName, out var type);

        return type;
    }
}