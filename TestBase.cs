using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;

namespace Ivanti;

internal abstract class TestBase
{
    protected readonly string ODataUrl;
    protected readonly HttpClient HttpClient;
    protected readonly IConfiguration Config;

    protected TestBase()
    {
        Config = new ConfigurationBuilder()
            .AddUserSecrets<TestBase>(optional: true)  // For local dev
            .AddEnvironmentVariables(prefix: "")            // For CI/CD
            .Build();
        ODataUrl = $"https://{Config["TEST_TENANT_URL"]}/api/odata/";
        string? apiKey = Config["TEST_REST_API_KEY"];
        HttpClient = new HttpClient();
        HttpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"rest_api_key={apiKey}");
        HttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }
}
