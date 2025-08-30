using EanToImageLambda.Models;

namespace EanToImageLambda.Services.Interfaces
{
    public interface IDynamoDbService
    {
        Task<Product?> GetProductByEanAsync(string ean);
        Task SaveProductAsync(Product product);
    }
}
