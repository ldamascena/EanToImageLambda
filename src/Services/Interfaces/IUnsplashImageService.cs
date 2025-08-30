namespace EanToImageLambda.Services.Interfaces
{
    public interface IUnsplashImageService
    {
        Task<string> GetImageUrlAsync(string query);
    }
}
