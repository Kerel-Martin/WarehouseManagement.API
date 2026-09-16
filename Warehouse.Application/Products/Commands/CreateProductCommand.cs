using MediatR;

namespace Warehouse.Application.Products.Commands;

public record CreateProductCommand( //A record is another C# type that is particularly convenient for data that represents a request/message.
    
    string Name,
    string SKU,
    string Description,
    decimal Price,
    int QuantityInStock,
    string SupplierName,
    DateTime ExpiryDate
) : IRequest<Guid>;