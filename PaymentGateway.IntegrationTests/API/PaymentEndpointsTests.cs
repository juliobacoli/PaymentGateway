using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace PaymentGateway.IntegrationTests.API;

public class PaymentEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public PaymentEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreatePayment_WithValidData_ShouldReturn200Ok()
    {
        // Arrange
        var request = new
        {
            amount = 100.50m,
            currency = "brl"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaymentResponse>();
        result.Should().NotBeNull();
        result!.Id.Should().NotBeNullOrEmpty();
        result.ClientSecret.Should().NotBeNullOrEmpty();
        result.ClientSecret.Should().StartWith("pi_");
    }

    [Fact]
    public async Task CreatePayment_WithZeroAmount_ShouldReturn400BadRequest()
    {
        // Arrange
        var request = new
        {
            amount = 0m,
            currency = "brl"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreatePayment_WithNegativeAmount_ShouldReturn400BadRequest()
    {
        // Arrange
        var request = new
        {
            amount = -50m,
            currency = "brl"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreatePayment_WithEmptyCurrency_ShouldReturn400BadRequest()
    {
        // Arrange
        var request = new
        {
            amount = 100m,
            currency = ""
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetPaymentStatus_WithExistingId_ShouldReturn200Ok()
    {
        // Arrange - Primeiro cria um pagamento
        var createRequest = new
        {
            amount = 75.00m,
            currency = "brl"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/payments", createRequest);
        var createResult = await createResponse.Content.ReadFromJsonAsync<PaymentResponse>();
        var paymentId = createResult!.Id;

        // Act - Consulta o pagamento criado
        var response = await _client.GetAsync($"/api/payments/{paymentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<PaymentResponse>();
        result.Should().NotBeNull();
        result!.Id.Should().Be(paymentId);
        result.Amount.Should().Be(75.00m);
        result.Currency.Should().Be("BRL");
        result.Status.Should().BeOneOf("Pending", "Processing", "Succeeded", "Failed");
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task GetPaymentStatus_WithNonExistingId_ShouldReturn404NotFound()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid().ToString();

        // Act
        var response = await _client.GetAsync($"/api/payments/{nonExistingId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetPaymentStatus_WithInvalidGuid_ShouldReturn404NotFound()
    {
        // Arrange
        var invalidId = "not-a-valid-guid";

        // Act
        var response = await _client.GetAsync($"/api/payments/{invalidId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // DTO real da aplicação
    private record PaymentResponse(
        string Id,
        decimal Amount,
        string Currency,
        string Status,
        string? Description,
        string? CustomerId,
        DateTime CreatedAt,
        DateTime? CompletedAt,
        string? ClientSecret
    );
}
