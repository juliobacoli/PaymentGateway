using FluentAssertions;
using Moq;
using PaymentGateway.Application.Interfaces;
using PaymentGateway.Application.UseCases;
using PaymentGateway.Domain.Entities;
using PaymentGateway.Domain.Interfaces;

namespace PaymentGateway.UnitTests.Application.UseCases;

public class GetPaymentStatusUseCaseTests
{
    private readonly Mock<IPaymentRepository> _mockRepository;
    private readonly Mock<IPaymentGatewayService> _mockGatewayService;
    private readonly GetPaymentStatusUseCase _useCase;

    public GetPaymentStatusUseCaseTests()
    {
        _mockRepository = new Mock<IPaymentRepository>();
        _mockGatewayService = new Mock<IPaymentGatewayService>();
        _useCase = new GetPaymentStatusUseCase(_mockRepository.Object, _mockGatewayService.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WithNonExistentPayment_ShouldThrowException()
    {
        // Arrange
        var paymentId = "non_existent_id";

        _mockRepository
            .Setup(x => x.GetByIdAsync(paymentId))
            .ReturnsAsync((Payment?)null);

        // Act
        Func<Task> act = async () => await _useCase.ExecuteAsync(paymentId);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Payment not found");

        _mockRepository.Verify(
            x => x.GetByIdAsync(paymentId),
            Times.Once);

        _mockGatewayService.Verify(
            x => x.GetPaymentStatusAsync(It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WithPaymentWithoutStripeId_ShouldReturnDirectly()
    {
        // Arrange
        var payment = new Payment(100m, "brl", "Test payment");
        var paymentId = payment.Id;

        _mockRepository
            .Setup(x => x.GetByIdAsync(paymentId))
            .ReturnsAsync(payment);

        // Act
        var response = await _useCase.ExecuteAsync(paymentId);

        // Assert
        response.Should().NotBeNull();
        response.Id.Should().Be(payment.Id);
        response.Amount.Should().Be(payment.Amount);
        response.Status.Should().Be("Pending");

        _mockRepository.Verify(
            x => x.GetByIdAsync(paymentId),
            Times.Once);

        _mockGatewayService.Verify(
            x => x.GetPaymentStatusAsync(It.IsAny<string>()),
            Times.Never);

        _mockRepository.Verify(
            x => x.UpdateAsync(It.IsAny<Payment>()),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WithStripeSucceededAndLocalProcessing_ShouldUpdateToSucceeded()
    {
        // Arrange
        var payment = new Payment(200m, "usd");
        var stripePaymentIntentId = "pi_test_sync_succeeded";
        payment.MarkAsProcessing(stripePaymentIntentId);
        var paymentId = payment.Id;

        _mockRepository
            .Setup(x => x.GetByIdAsync(paymentId))
            .ReturnsAsync(payment);

        _mockGatewayService
            .Setup(x => x.GetPaymentStatusAsync(stripePaymentIntentId))
            .ReturnsAsync("succeeded");

        _mockRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Payment>()))
            .Returns(Task.CompletedTask);

        // Act
        var response = await _useCase.ExecuteAsync(paymentId);

        // Assert
        payment.Status.Should().Be(PaymentStatus.Succeeded);
        payment.CompletedAt.Should().NotBeNull();

        response.Status.Should().Be("Succeeded");

        _mockRepository.Verify(
            x => x.GetByIdAsync(paymentId),
            Times.Once);

        _mockGatewayService.Verify(
            x => x.GetPaymentStatusAsync(stripePaymentIntentId),
            Times.Once);

        _mockRepository.Verify(
            x => x.UpdateAsync(payment),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithStripeSucceededAndLocalAlreadySucceeded_ShouldNotUpdate()
    {
        // Arrange
        var payment = new Payment(150m, "eur");
        var stripePaymentIntentId = "pi_test_idempotent";
        payment.MarkAsProcessing(stripePaymentIntentId);
        payment.MarkAsSucceeded(); // Já está Succeeded
        var paymentId = payment.Id;

        _mockRepository
            .Setup(x => x.GetByIdAsync(paymentId))
            .ReturnsAsync(payment);

        _mockGatewayService
            .Setup(x => x.GetPaymentStatusAsync(stripePaymentIntentId))
            .ReturnsAsync("succeeded");

        // Act
        var response = await _useCase.ExecuteAsync(paymentId);

        // Assert
        payment.Status.Should().Be(PaymentStatus.Succeeded);
        response.Status.Should().Be("Succeeded");

        _mockRepository.Verify(
            x => x.GetByIdAsync(paymentId),
            Times.Once);

        _mockGatewayService.Verify(
            x => x.GetPaymentStatusAsync(stripePaymentIntentId),
            Times.Once);

        // Idempotência: NÃO deve chamar UpdateAsync porque já está Succeeded
        _mockRepository.Verify(
            x => x.UpdateAsync(It.IsAny<Payment>()),
            Times.Never);
    }
}
