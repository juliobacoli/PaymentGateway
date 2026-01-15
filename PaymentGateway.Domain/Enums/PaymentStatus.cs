namespace PaymentGateway.Domain.Entities;

public enum PaymentStatus
{
    Pending,
    Processing,
    Succeeded,
    Failed,
    Cancelled
}
