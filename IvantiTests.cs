using System.Text.Json;

namespace Ivanti;

internal sealed class IvantiTests : TestBase
{

    [Test]
    internal async Task EnsureSecretsAreAccessableInGithubActions()
    {
        string? apiKey = Config["TEST_ENVIRONMENT_VARIABLE"];

        await Assert.That(apiKey).IsNotNullOrEmpty();
        await Assert.That(apiKey).IsEqualTo("This is a secret");
    }

    [Test]
    internal async Task GetIncidentByNumber_ReturnsValidResponse()
    {
        // Arrange
        string url = $"{ODataUrl}businessobject/incidents?$filter=IncidentNumber eq 1339884";

        // Act
        var response = await HttpClient.GetAsync(url);
        Console.WriteLine(response.Content);

        // Assert
        await Assert.That(response.IsSuccessStatusCode).IsTrue();
        var content = await response.Content.ReadAsStringAsync();
        await Assert.That(content).IsNotNullOrEmpty();

        // Optionally, parse JSON and check structure
        using var doc = JsonDocument.Parse(content);
        var root = doc.RootElement;
        // Assuming the response has a structure, e.g., value array
        await Assert.That(root.TryGetProperty("value", out var value)).IsTrue();
        await Assert.That(value.ValueKind).IsEqualTo(JsonValueKind.Array);
    }
}
