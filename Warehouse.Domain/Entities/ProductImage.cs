namespace Warehouse.Domain.Entities;

public class ProductImage
{
    public Guid ProductId { get; private set; }

    public string FileName { get; private set; }

    public string FilePath { get; private set; }

    private ProductImage()
    {
        FileName = string.Empty;
        FilePath = string.Empty;
    }

    public ProductImage(
        Guid productId,
        string fileName,
        string filePath)
    {
        ProductId = productId;
        FileName = fileName;
        FilePath = filePath;
    }
}