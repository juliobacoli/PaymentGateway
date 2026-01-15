using FluentAssertions;
using PaymentGateway.Domain.Entities;

namespace PaymentGateway.UnitTests.Domain.Entities;

public class PaymentTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreatePayment()
    {
        // Arrange
        var amount = 100.50m;
        var currency = "brl";
        var description = "Test payment";
        var customerId = "customer_123";

        // Act
        var payment = new Payment(amount, currency, description, customerId);

        // Assert
        payment.Amount.Should().Be(amount);
        payment.Currency.Should().Be("BRL"); // Currency é convertida para maiúscula
        payment.Description.Should().Be(description);
        payment.CustomerId.Should().Be(customerId);
        payment.Status.Should().Be(PaymentStatus.Pending);
    }

    [Fact]
    public void Constructor_WithZeroAmount_ShouldThrowException()
    {
        // Arrange
        var amount = 0m;
        var currency = "brl";

        // Act
        Action act = () => new Payment(amount, currency);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Amount must be greater than zero");
    }

    [Fact]
    public void Constructor_WithNegativeAmount_ShouldThrowException()
    {
        // Arrange
        var amount = -50m;
        var currency = "brl";

        // Act
        Action act = () => new Payment(amount, currency);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Amount must be greater than zero");
    }

    [Fact]
    public void Constructor_WithEmptyCurrency_ShouldThrowException()
    {
        // Arrange
        var amount = 100m;
        var currency = "";

        // Act
        Action act = () => new Payment(amount, currency);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Currency is required");
    }

    [Fact]
    public void Constructor_WithNullCurrency_ShouldThrowException()
    {
        // Arrange
        var amount = 100m;
        string currency = null!;

        // Act
        Action act = () => new Payment(amount, currency);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Currency is required");
    }

    [Fact]
    public void Constructor_ShouldSetStatusAsPending()
    {
        // Arrange & Act
        var payment = new Payment(100m, "brl");

        // Assert
        payment.Status.Should().Be(PaymentStatus.Pending);
    }

    [Fact]
    public void Constructor_ShouldGenerateId()
    {
        // Arrange & Act
        var payment = new Payment(100m, "brl");

        // Assert
        payment.Id.Should().NotBeNullOrEmpty();
        Guid.TryParse(payment.Id, out _).Should().BeTrue();
    }

    [Fact]
    public void Constructor_ShouldSetCreatedAt()
    {
        // Arrange
        var beforeCreation = DateTime.UtcNow;

        // Act
        var payment = new Payment(100m, "brl");

        // Assert
        var afterCreation = DateTime.UtcNow;
        payment.CreatedAt.Should().BeOnOrAfter(beforeCreation);
        payment.CreatedAt.Should().BeOnOrBefore(afterCreation);
    }

    [Fact]
    public void MarkAsSucceeded_ShouldSetStatusAndCompletedAt()
    {
        // Arrange
        var payment = new Payment(100m, "brl");
        var beforeCompletion = DateTime.UtcNow;

        // Act
        payment.MarkAsSucceeded();

        // Assert
        var afterCompletion = DateTime.UtcNow;
        payment.Status.Should().Be(PaymentStatus.Succeeded);
        payment.CompletedAt.Should().NotBeNull();
        payment.CompletedAt.Should().BeOnOrAfter(beforeCompletion);
        payment.CompletedAt.Should().BeOnOrBefore(afterCompletion);
    }

    [Fact]
    public void MarkAsFailed_ShouldSetStatusAndCompletedAt()
    {
        // Arrange
        var payment = new Payment(100m, "brl");
        var beforeCompletion = DateTime.UtcNow;

        // Act
        payment.MarkAsFailed();

        // Assert
        var afterCompletion = DateTime.UtcNow;
        payment.Status.Should().Be(PaymentStatus.Failed);
        payment.CompletedAt.Should().NotBeNull();
        payment.CompletedAt.Should().BeOnOrAfter(beforeCompletion);
        payment.CompletedAt.Should().BeOnOrBefore(afterCompletion);
    }

    [Fact]
    public void MarkAsProcessing_ShouldSetStatusAndStripeId()
    {
        // Arrange
        var payment = new Payment(100m, "brl");
        var stripePaymentIntentId = "pi_test_123456789";

        // Act
        payment.MarkAsProcessing(stripePaymentIntentId);

        // Assert
        payment.Status.Should().Be(PaymentStatus.Processing);
        payment.StripePaymentIntentId.Should().Be(stripePaymentIntentId);
        payment.CompletedAt.Should().BeNull(); // Processing não completa o pagamento
    }
}
