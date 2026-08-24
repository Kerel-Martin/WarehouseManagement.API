using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Products.Commands;

public class UploadProductImageHandler
    : IRequestHandler<UploadProductImageCommand, ProductImage?>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductImageRepository _imageRepository;

    public UploadProductImageHandler(
        IProductRepository productRepository,
        IProductImageRepository imageRepository)
    {
        _productRepository = productRepository;
        _imageRepository = imageRepository;
    }

    public async Task<ProductImage?> Handle(
        UploadProductImageCommand command,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository
            .GetByIdAsync(command.ProductId,cancellationToken);

        if (product == null || product.IsArchived)
        {
            return null;
        }

        var filePath = _imageRepository.GetFilePath(
            command.FileName);

        await _imageRepository.SaveAsync(
            command.ProductId,
            command.FileName,
            command.FileStream);

        var productImage = new ProductImage(
            command.ProductId,
            command.FileName,
            filePath);

        return productImage;
    }
}