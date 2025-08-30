using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;
using EanToImageLambda.Services.Interfaces;

public class ParameterStoreService : IParameterStoreService
{
    private readonly IAmazonSimpleSystemsManagement _ssm;

    public ParameterStoreService(IAmazonSimpleSystemsManagement ssm)
    {
        _ssm = ssm;
    }

    public async Task<string> GetParameterAsync(string name)
    {
        var request = new GetParameterRequest
        {
            Name = name,
            WithDecryption = true
        };

        var response = await _ssm.GetParameterAsync(request);
        return response.Parameter.Value;
    }
}
