namespace PaymentGateway.Application.DTOs;

public record PaymentResponse(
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
