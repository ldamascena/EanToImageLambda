using EanToImageLambda.Services.Interfaces;
using System.Net.Http.Json;

namespace EanToImageLambda.Services;

public class UnsplashImageService : IUnsplashImageService
{
    private readonly HttpClient _httpClient;
    private readonly IParameterStoreService _parameterStoreService;
    private record UnsplashResponse(List<Result>? Results);
    private record Result(Urls? Urls);
    private record Urls(string? Small);

    public UnsplashImageService(HttpClient httpClient, IParameterStoreService parameterStoreService)
    {
        _httpClient = httpClient;
        _parameterStoreService = parameterStoreService;
    }

    public async Task<string> GetImageUrlAsync(string query)
    {
        var _accessKey = await _parameterStoreService.GetParameterAsync("unsplash_access_key");

        var url = $"https://api.unsplash.com/search/photos?query={Uri.EscapeDataString(query)}&per_page=1&client_id={_accessKey}";
        var result = await _httpClient.GetFromJsonAsync<UnsplashResponse>(url);

        return result?.Results?.FirstOrDefault()?.Urls?.Small
               ?? "https://via.placeholder.com/150";
    }


}
