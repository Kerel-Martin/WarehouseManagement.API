namespace Warehouse.Domain.Repositories;

public interface IProductImageRepository
{
    Task SaveAsync(
        Guid productId,
        string fileName,
        Stream fileStream);

    string GetFilePath(string fileName);
}