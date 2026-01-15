using FluentAssertions;
using Moq;
using PaymentGateway.Application.DTOs;
using PaymentGateway.Application.Interfaces;
using PaymentGateway.Application.UseCases;
using PaymentGateway.Domain.Entities;
using PaymentGateway.Domain.Interfaces;

namespace PaymentGateway.UnitTests.Application.UseCases;

public class CreatePaymentUseCaseTests
{
    private readonly Mock<IPaymentRepository> _mockRepository;
    private readonly Mock<IPaymentGatewayService> _mockGatewayService;
    private readonly CreatePaymentUseCase _useCase;

    public CreatePaymentUseCaseTests()
    {
        _mockRepository = new Mock<IPaymentRepository>();
        _mockGatewayService = new Mock<IPaymentGatewayService>();
        _useCase = new CreatePaymentUseCase(_mockRepository.Object, _mockGatewayService.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WithValidRequest_ShouldCreatePaymentSuccessfully()
    {
        // Arrange
        var request = new CreatePaymentRequest(
            Amount: 100.50m,
            Currency: "brl",
            Description: "Test payment",
            CustomerId: "customer_123"
        );

        var paymentIntentId = "pi_test_123456789";
        var clientSecret = "pi_test_123456789_secret_abc";

        _mockRepository
            .Setup(x => x.CreateAsync(It.IsAny<Payment>()))
            .ReturnsAsync((Payment p) => p);

        _mockGatewayService
            .Setup(x => x.CreatePaymentIntentAsync(It.IsAny<decimal>(), It.IsAny<string>()))
            .ReturnsAsync((paymentIntentId, clientSecret));

        _mockRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Payment>()))
            .Returns(Task.CompletedTask);

        // Act
        var response = await _useCase.ExecuteAsync(request);

        // Assert
        response.Should().NotBeNull();
        response.Amount.Should().Be(request.Amount);
        response.Currency.Should().Be("BRL"); // Convertido para maiúscula
        response.Description.Should().Be(request.Description);
        response.CustomerId.Should().Be(request.CustomerId);
        response.Status.Should().Be("Processing");
        response.ClientSecret.Should().Be(clientSecret);
        response.Id.Should().NotBeNullOrEmpty();
        response.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        response.CompletedAt.Should().BeNull();

        _mockRepository.Verify(
            x => x.CreateAsync(It.IsAny<Payment>()),
            Times.Once);

        _mockGatewayService.Verify(
            x => x.CreatePaymentIntentAsync(It.IsAny<decimal>(), It.IsAny<string>()),
            Times.Once);

        _mockRepository.Verify(
            x => x.UpdateAsync(It.IsAny<Payment>()),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithMinimalRequest_ShouldCreatePaymentWithoutOptionalFields()
    {
        // Arrange
        var request = new CreatePaymentRequest(
            Amount: 50m,
            Currency: "usd"
        );

        var paymentIntentId = "pi_minimal_test";
        var clientSecret = "pi_minimal_test_secret";

        _mockRepository
            .Setup(x => x.CreateAsync(It.IsAny<Payment>()))
            .ReturnsAsync((Payment p) => p);

        _mockGatewayService
            .Setup(x => x.CreatePaymentIntentAsync(It.IsAny<decimal>(), It.IsAny<string>()))
            .ReturnsAsync((paymentIntentId, clientSecret));

        _mockRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Payment>()))
            .Returns(Task.CompletedTask);

        // Act
        var response = await _useCase.ExecuteAsync(request);

        // Assert
        response.Description.Should().BeNull();
        response.CustomerId.Should().BeNull();
        response.Amount.Should().Be(50m);
        response.Currency.Should().Be("USD");
        response.Status.Should().Be("Processing");
    }

    [Fact]
    public async Task ExecuteAsync_ShouldCallRepositoryAndGatewayInCorrectOrder()
    {
        // Arrange
        var request = new CreatePaymentRequest(100m, "eur");
        var callOrder = new List<string>();

        _mockRepository
            .Setup(x => x.CreateAsync(It.IsAny<Payment>()))
            .Callback(() => callOrder.Add("CreateAsync"))
            .ReturnsAsync((Payment p) => p);

        _mockGatewayService
            .Setup(x => x.CreatePaymentIntentAsync(It.IsAny<decimal>(), It.IsAny<string>()))
            .Callback(() => callOrder.Add("CreatePaymentIntentAsync"))
            .ReturnsAsync(("pi_test", "secret_test"));

        _mockRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Payment>()))
            .Callback(() => callOrder.Add("UpdateAsync"))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync(request);

        // Assert
        callOrder.Should().ContainInOrder("CreateAsync", "CreatePaymentIntentAsync", "UpdateAsync");
    }

    [Fact]
    public async Task ExecuteAsync_WithLargeAmount_ShouldHandleCorrectly()
    {
        // Arrange
        var request = new CreatePaymentRequest(
            Amount: 999999.99m,
            Currency: "brl"
        );

        _mockRepository
            .Setup(x => x.CreateAsync(It.IsAny<Payment>()))
            .ReturnsAsync((Payment p) => p);

        _mockGatewayService
            .Setup(x => x.CreatePaymentIntentAsync(request.Amount, request.Currency))
            .ReturnsAsync(("pi_large", "secret_large"));

        _mockRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Payment>()))
            .Returns(Task.CompletedTask);

        // Act
        var response = await _useCase.ExecuteAsync(request);

        // Assert
        response.Amount.Should().Be(999999.99m);
        response.Status.Should().Be("Processing");

        _mockGatewayService.Verify(
            x => x.CreatePaymentIntentAsync(999999.99m, "BRL"),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldConvertCurrencyToUpperCase()
    {
        // Arrange
        var request = new CreatePaymentRequest(
            Amount: 100m,
            Currency: "gbp" // lowercase
        );

        _mockRepository
            .Setup(x => x.CreateAsync(It.IsAny<Payment>()))
            .ReturnsAsync((Payment p) => p);

        _mockGatewayService
            .Setup(x => x.CreatePaymentIntentAsync(It.IsAny<decimal>(), "GBP"))
            .ReturnsAsync(("pi_gbp", "secret_gbp"));

        _mockRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Payment>()))
            .Returns(Task.CompletedTask);

        // Act
        var response = await _useCase.ExecuteAsync(request);

        // Assert
        response.Currency.Should().Be("GBP");

        _mockGatewayService.Verify(
            x => x.CreatePaymentIntentAsync(100m, "GBP"),
            Times.Once);
    }
}
