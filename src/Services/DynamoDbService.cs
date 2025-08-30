using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using EanToImageLambda.Models;
using EanToImageLambda.Services.Interfaces;

namespace EanToImageLambda.Services;

public class DynamoDbService : IDynamoDbService
{
    private readonly IAmazonDynamoDB _ddb;
    private readonly DynamoDBContext _context;

    public DynamoDbService(IAmazonDynamoDB ddb)
    {
        _ddb = ddb;
        _context = new DynamoDBContext(_ddb);
    }

    public async Task<Product?> GetProductByEanAsync(string ean)
    {
        return await _context.LoadAsync<Product>(ean);
    }

    public async Task SaveProductAsync(Product product)
    {
        await _context.SaveAsync(product);
    }
}
