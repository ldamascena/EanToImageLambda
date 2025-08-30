namespace EanToImageLambda.Services.Interfaces
{
    public interface IEanLookupService
    {
        Task<string?> LookupProductNameAsync(string ean);
    }
}
