using FluentAssertions;
using Moq;
using PaymentGateway.Application.UseCases;
using PaymentGateway.Domain.Entities;
using PaymentGateway.Domain.Interfaces;

namespace PaymentGateway.UnitTests.Application.UseCases;

public class ProcessWebhookEventUseCaseTests
{
    private readonly Mock<IPaymentRepository> _mockRepository;
    private readonly ProcessWebhookEventUseCase _useCase;

    public ProcessWebhookEventUseCaseTests()
    {
        _mockRepository = new Mock<IPaymentRepository>();
        _useCase = new ProcessWebhookEventUseCase(_mockRepository.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WithPaymentIntentSucceeded_ShouldMarkPaymentAsSucceeded()
    {
        // Arrange
        var paymentIntentId = "pi_test_123456789";
        var payment = new Payment(100m, "brl");
        payment.MarkAsProcessing(paymentIntentId);

        _mockRepository
            .Setup(x => x.GetByStripePaymentIntentIdAsync(paymentIntentId))
            .ReturnsAsync(new List<Payment> { payment });

        _mockRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Payment>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync("payment_intent.succeeded", paymentIntentId);

        // Assert
        payment.Status.Should().Be(PaymentStatus.Succeeded);
        payment.CompletedAt.Should().NotBeNull();

        _mockRepository.Verify(
            x => x.GetByStripePaymentIntentIdAsync(paymentIntentId),
            Times.Once);

        _mockRepository.Verify(
            x => x.UpdateAsync(payment),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithPaymentIntentFailed_ShouldMarkPaymentAsFailed()
    {
        // Arrange
        var paymentIntentId = "pi_test_987654321";
        var payment = new Payment(50m, "usd");
        payment.MarkAsProcessing(paymentIntentId);

        _mockRepository
            .Setup(x => x.GetByStripePaymentIntentIdAsync(paymentIntentId))
            .ReturnsAsync(new List<Payment> { payment });

        _mockRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Payment>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync("payment_intent.payment_failed", paymentIntentId);

        // Assert
        payment.Status.Should().Be(PaymentStatus.Failed);
        payment.CompletedAt.Should().NotBeNull();

        _mockRepository.Verify(
            x => x.GetByStripePaymentIntentIdAsync(paymentIntentId),
            Times.Once);

        _mockRepository.Verify(
            x => x.UpdateAsync(payment),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithPaymentNotFound_ShouldNotCallUpdate()
    {
        // Arrange
        var paymentIntentId = "pi_nonexistent";

        _mockRepository
            .Setup(x => x.GetByStripePaymentIntentIdAsync(paymentIntentId))
            .ReturnsAsync(new List<Payment>());

        // Act
        await _useCase.ExecuteAsync("payment_intent.succeeded", paymentIntentId);

        // Assert
        _mockRepository.Verify(
            x => x.GetByStripePaymentIntentIdAsync(paymentIntentId),
            Times.Once);

        _mockRepository.Verify(
            x => x.UpdateAsync(It.IsAny<Payment>()),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WithNullPayments_ShouldNotCallUpdate()
    {
        // Arrange
        var paymentIntentId = "pi_null_test";

        _mockRepository
            .Setup(x => x.GetByStripePaymentIntentIdAsync(paymentIntentId))
            .ReturnsAsync((IEnumerable<Payment>?)null);

        // Act
        await _useCase.ExecuteAsync("payment_intent.succeeded", paymentIntentId);

        // Assert
        _mockRepository.Verify(
            x => x.GetByStripePaymentIntentIdAsync(paymentIntentId),
            Times.Once);

        _mockRepository.Verify(
            x => x.UpdateAsync(It.IsAny<Payment>()),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WithUnhandledEventType_ShouldNotUpdatePayment()
    {
        // Arrange
        var paymentIntentId = "pi_test_unhandled";
        var payment = new Payment(75m, "eur");
        payment.MarkAsProcessing(paymentIntentId);
        var initialStatus = payment.Status;

        _mockRepository
            .Setup(x => x.GetByStripePaymentIntentIdAsync(paymentIntentId))
            .ReturnsAsync(new List<Payment> { payment });

        // Act
        await _useCase.ExecuteAsync("payment_intent.created", paymentIntentId);

        // Assert
        payment.Status.Should().Be(initialStatus); // Status não mudou
        payment.CompletedAt.Should().BeNull();

        _mockRepository.Verify(
            x => x.GetByStripePaymentIntentIdAsync(paymentIntentId),
            Times.Once);

        _mockRepository.Verify(
            x => x.UpdateAsync(It.IsAny<Payment>()),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WithMultiplePayments_ShouldProcessFirstOne()
    {
        // Arrange
        var paymentIntentId = "pi_test_multiple";
        var payment1 = new Payment(100m, "brl");
        var payment2 = new Payment(200m, "brl");
        payment1.MarkAsProcessing(paymentIntentId);
        payment2.MarkAsProcessing(paymentIntentId);

        _mockRepository
            .Setup(x => x.GetByStripePaymentIntentIdAsync(paymentIntentId))
            .ReturnsAsync(new List<Payment> { payment1, payment2 });

        _mockRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Payment>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync("payment_intent.succeeded", paymentIntentId);

        // Assert
        payment1.Status.Should().Be(PaymentStatus.Succeeded);
        payment2.Status.Should().Be(PaymentStatus.Processing); // Não foi atualizado

        _mockRepository.Verify(
            x => x.UpdateAsync(payment1),
            Times.Once);

        _mockRepository.Verify(
            x => x.UpdateAsync(payment2),
            Times.Never);
    }
}
