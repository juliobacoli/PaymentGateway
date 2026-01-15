using PaymentGateway.Domain.Entities;
using PaymentGateway.Domain.Interfaces;

namespace PaymentGateway.Application.UseCases;

public class ProcessWebhookEventUseCase
{
    private readonly IPaymentRepository _paymentRepository;

    public ProcessWebhookEventUseCase(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task ExecuteAsync(string eventType, string paymentIntentId)
    {
        var payments = await _paymentRepository.GetByStripePaymentIntentIdAsync(paymentIntentId);

        if (payments == null || !payments.Any())
            return;

        var payment = payments.First();

        switch (eventType)
        {
            case "payment_intent.succeeded":
                payment.MarkAsSucceeded();
                await _paymentRepository.UpdateAsync(payment);
                break;

            case "payment_intent.payment_failed":
                payment.MarkAsFailed();
                await _paymentRepository.UpdateAsync(payment);
                break;
        }
    }
}
