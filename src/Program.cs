using Amazon.DynamoDBv2;
using Amazon.SimpleSystemsManagement;
using EanToImageLambda.Services;
using EanToImageLambda.Services.Interfaces;
using FluentValidation;
using EanToImageLambda.Features.Product;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAWSLambdaHosting(LambdaEventSource.HttpApi);

builder.Services.AddValidatorsFromAssemblyContaining<ProductRequestValidator>();

builder.Services.AddAWSService<IAmazonDynamoDB>();
builder.Services.AddAWSService<IAmazonSimpleSystemsManagement>();

builder.Services.AddHttpClient();
builder.Services.AddSingleton<IAmazonDynamoDB, AmazonDynamoDBClient>();
builder.Services.AddSingleton<IParameterStoreService, ParameterStoreService>();
builder.Services.AddSingleton<IEanLookupService, EanLookupService>();
builder.Services.AddSingleton<IUnsplashImageService, UnsplashImageService>();
builder.Services.AddSingleton<IDynamoDbService, DynamoDbService>();

var app = builder.Build();

app.MapPost("/product", async (ProductRequest request, IValidator<ProductRequest> validator, IParameterStoreService parameterStoreService, IEanLookupService _eanService, IUnsplashImageService _unsplashImageService, IDynamoDbService _dbService) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
    {
        return Results.BadRequest(validationResult.Errors.Select(e => new
        {
            Field = e.PropertyName,
            Error = e.ErrorMessage
        }));
    }

    var product = await _dbService.GetProductByEanAsync(request.Ean);
    if (product != null)
        return Results.Ok(new ProductResponse(product.EAN, product.Name, product.ImageUrl));

    var productName = await _eanService.LookupProductNameAsync(request.Ean);
    if (string.IsNullOrWhiteSpace(productName))
        return Results.NotFound(new { Message = "Product not found for the provided EAN." });

    var imageUrl = await _unsplashImageService.GetImageUrlAsync(productName);

    var entity = new EanToImageLambda.Models.Product
    {
        EAN = request.Ean,
        Name = productName,
        ImageUrl = imageUrl,
        CreatedAt = DateTime.UtcNow
    };

    await _dbService.SaveProductAsync(entity);

    return Results.Ok(new ProductResponse(entity.EAN, entity.Name, entity.ImageUrl));
});

app.Run();
