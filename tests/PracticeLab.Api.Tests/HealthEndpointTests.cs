using Microsoft.AspNetCore.Mvc.Testing;

public sealed class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HealthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetHealth_ReturnsOk()
    {
        HttpClient httpClient = _factory.CreateClient();
        HttpResponseMessage response = await httpClient.GetAsync("/health");
        response.EnsureSuccessStatusCode();
    }
}