using PaymentGateway.Application.DTOs;
using PaymentGateway.Application.Interfaces;
using PaymentGateway.Domain.Entities;
using PaymentGateway.Domain.Interfaces;

namespace PaymentGateway.Application.UseCases;

public class GetPaymentStatusUseCase
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentGatewayService _paymentGatewayService;

    public GetPaymentStatusUseCase(IPaymentRepository paymentRepository, IPaymentGatewayService paymentGatewayService)
    {
        _paymentRepository = paymentRepository;
        _paymentGatewayService = paymentGatewayService;
    }

    public async Task<PaymentResponse> ExecuteAsync(string paymentId)
    {
        var payment = await _paymentRepository.GetByIdAsync(paymentId);

        if (payment == null)
            throw new Exception("Payment not found");

        if (!string.IsNullOrEmpty(payment.StripePaymentIntentId))
        {
            var stripeStatus = await _paymentGatewayService.GetPaymentStatusAsync(payment.StripePaymentIntentId);

            if (stripeStatus == "succeeded" && payment.Status != PaymentStatus.Succeeded)
            {
                payment.MarkAsSucceeded();
                await _paymentRepository.UpdateAsync(payment);
            }
            else if (stripeStatus == "failed" && payment.Status != PaymentStatus.Failed)
            {
                payment.MarkAsFailed();
                await _paymentRepository.UpdateAsync(payment);
            }
        }

        return new PaymentResponse(
            payment.Id,
            payment.Amount,
            payment.Currency,
            payment.Status.ToString(),
            payment.Description,
            payment.CustomerId,
            payment.CreatedAt,
            payment.CompletedAt,
            null
        );
    }
}
