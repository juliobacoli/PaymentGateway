namespace PaymentGateway.Application.Interfaces;

public interface IPaymentGatewayService
{
    Task<(string PaymentIntentId, string ClientSecret)> CreatePaymentIntentAsync(decimal amount, string currency);
    Task<string> GetPaymentStatusAsync(string paymentIntentId);
}
