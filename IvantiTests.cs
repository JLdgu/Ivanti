using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Ivanti;

internal sealed class IvantiTests
{
    private readonly string _odataUrl;
    private readonly HttpClient _httpClient = new();

    internal IvantiTests()
    {
        //IConfiguration config = new ConfigurationBuilder()
        //    .AddUserSecrets<IvantiTests>(optional: true)  // For local dev
        //    .AddEnvironmentVariables(prefix: "")          // For CI/CD  
        //    .Build();
        //_odataUrl = $"https://{config["TenantUrl"]}/api/odata/";
        //string? apiKey = config["RestApiKey"];
        //_httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"rest_api_key={apiKey}");
        //_httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    [Test]
    internal async Task Secrets()
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddUserSecrets<IvantiTests>(optional: true)  // For local dev
            .AddEnvironmentVariables(prefix: "")          // For CI/CD  
            .Build();
        
        string? apiKey = config["ActionsTestEnvironmentVariable"];

        await Assert.That(apiKey).IsNotNullOrEmpty();
        await Assert.That(apiKey).IsEqualTo("This is a secret");
    }

    //[Test]
    //internal async Task GetIncidentByNumber_ReturnsValidResponse()
    //{
    //    // Arrange
    //    string url = $"{_odataUrl}businessobject/incidents?$filter=IncidentNumber eq 1339884";

    //    // Act
    //    var response = await _httpClient.GetAsync(url);
    //    Console.WriteLine( response.Content );

    //    // Assert
    //    await Assert.That(response.IsSuccessStatusCode).IsTrue();
    //    var content = await response.Content.ReadAsStringAsync();
    //    await Assert.That(content).IsNotNullOrEmpty();

    //    // Optionally, parse JSON and check structure
    //    using var doc = JsonDocument.Parse(content);
    //    var root = doc.RootElement;
    //    // Assuming the response has a structure, e.g., value array
    //    await Assert.That(root.TryGetProperty("value", out var value)).IsTrue();
    //    await Assert.That(value.ValueKind).IsEqualTo(JsonValueKind.Array);        
    //}    
}
