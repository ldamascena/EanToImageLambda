using EanToImageLambda.Services.Interfaces;
using System.Text.Json.Serialization;

namespace EanToImageLambda.Services;

public class EanLookupService : IEanLookupService
{
    private readonly HttpClient _httpClient;

    private record Product(
        [property: JsonPropertyName("generic_name")] string? GenericName,
        [property: JsonPropertyName("brands")] string? Brands
    );

    private record OpenFoodFactsResponse(
        [property: JsonPropertyName("product")] Product? Product
    );

    public EanLookupService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string?> LookupProductNameAsync(string ean)
    {
        try
        {
            var url = $"https://world.openfoodfacts.net/api/v2/product/{ean}";
            var response = await _httpClient.GetFromJsonAsync<OpenFoodFactsResponse>(url);

            return response?.Product?.Brands
                   ?? response?.Product?.GenericName;
        }
        catch
        {
            return null;
        }
    }
}
