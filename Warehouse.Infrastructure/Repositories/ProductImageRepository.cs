using Warehouse.Domain.Repositories;

namespace Warehouse.Infrastructure.Repositories;

public class ProductImageRepository : IProductImageRepository
{
    private readonly string _uploadPath;

    public ProductImageRepository()
    {
        _uploadPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "uploads");

        Directory.CreateDirectory(_uploadPath);
    }

    public async Task SaveAsync(
        Guid productId,
        string fileName,
        Stream fileStream)
    {
        var filePath = Path.Combine(
            _uploadPath,
            fileName);

        using var stream = new FileStream(
            filePath,
            FileMode.Create);

        await fileStream.CopyToAsync(stream);
    }

    public string GetFilePath(string fileName)
    {
        return "/uploads/" + fileName;
    }
}