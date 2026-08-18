using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Products.Commands;

public record UploadProductImageCommand(
    Guid ProductId,
    string FileName,
    Stream FileStream
) : IRequest<ProductImage?>;