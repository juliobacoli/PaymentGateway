namespace PaymentGateway.Application.DTOs;

public record CreatePaymentRequest(
    decimal Amount,
    string Currency,
    string? Description = null,
    string? CustomerId = null
);
