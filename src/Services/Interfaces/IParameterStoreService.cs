namespace EanToImageLambda.Services.Interfaces
{
    public interface IParameterStoreService
    {
        Task<string?> GetParameterAsync(string parameterName);
    }
}
