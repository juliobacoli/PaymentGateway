namespace PaymentGateway.Domain.Entities;

public class Payment
{
    public string Id { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? Description { get; private set; }
    public string? CustomerId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? StripePaymentIntentId { get; private set; }

    private Payment() { } // EF

    public Payment(decimal amount, string currency, string? description = null, string? customerId = null)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero");
        if (string.IsNullOrWhiteSpace(currency)) throw new ArgumentException("Currency is required");

        Id = Guid.NewGuid().ToString();
        Amount = amount;
        Currency = currency.ToUpper();
        Status = PaymentStatus.Pending;
        Description = description;
        CustomerId = customerId;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsProcessing(string stripePaymentIntentId)
    {
        StripePaymentIntentId = stripePaymentIntentId;
        Status = PaymentStatus.Processing;
    }

    public void MarkAsSucceeded()
    {
        Status = PaymentStatus.Succeeded;
        CompletedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed()
    {
        Status = PaymentStatus.Failed;
        CompletedAt = DateTime.UtcNow;
    }
}
