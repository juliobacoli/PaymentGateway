using PaymentGateway.Application.Interfaces;
using Stripe;

namespace PaymentGateway.Infrastructure.Services;

public class StripePaymentGatewayService : IPaymentGatewayService
{
    private readonly PaymentIntentService _paymentIntentService;

    public StripePaymentGatewayService(string apiKey)
    {
        StripeConfiguration.ApiKey = apiKey;
        _paymentIntentService = new PaymentIntentService();
    }

    public async Task<(string PaymentIntentId, string ClientSecret)> CreatePaymentIntentAsync(decimal amount, string currency)
    {
        var options = new PaymentIntentCreateOptions
        {
            Amount = (long)(amount * 100), // Stripe usa centavos
            Currency = currency.ToLower(),
            AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
            {
                Enabled = true,
                AllowRedirects = "never" // Desabilita métodos com redirecionamento
            }
        };

        var paymentIntent = await _paymentIntentService.CreateAsync(options);

        return (paymentIntent.Id, paymentIntent.ClientSecret);
    }

    public async Task<string> GetPaymentStatusAsync(string paymentIntentId)
    {
        var paymentIntent = await _paymentIntentService.GetAsync(paymentIntentId);
        return paymentIntent.Status;
    }
}
