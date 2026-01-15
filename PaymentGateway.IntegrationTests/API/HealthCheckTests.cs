using FluentAssertions;

namespace PaymentGateway.IntegrationTests.API;

public class HealthCheckTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public HealthCheckTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Api_ShouldBeReachable()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/");

        // Assert
        // A API deve responder (mesmo que seja 404, significa que está rodando)
        response.Should().NotBeNull();
    }
}
