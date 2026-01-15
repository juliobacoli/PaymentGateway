using PaymentGateway.Application.DTOs;
using PaymentGateway.Application.Interfaces;
using PaymentGateway.Domain.Entities;
using PaymentGateway.Domain.Interfaces;

namespace PaymentGateway.Application.UseCases;

public class CreatePaymentUseCase
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentGatewayService _paymentGatewayService;

    public CreatePaymentUseCase(IPaymentRepository paymentRepository, IPaymentGatewayService paymentGatewayService)
    {
        _paymentRepository = paymentRepository;
        _paymentGatewayService = paymentGatewayService;
    }

    public async Task<PaymentResponse> ExecuteAsync(CreatePaymentRequest request)
    {
        var payment = new Payment(request.Amount, request.Currency, request.Description, request.CustomerId);

        await _paymentRepository.CreateAsync(payment);

        var (paymentIntentId, clientSecret) = await _paymentGatewayService.CreatePaymentIntentAsync(
            payment.Amount,
            payment.Currency
        );

        payment.MarkAsProcessing(paymentIntentId);
        await _paymentRepository.UpdateAsync(payment);

        return new PaymentResponse(
            payment.Id,
            payment.Amount,
            payment.Currency,
            payment.Status.ToString(),
            payment.Description,
            payment.CustomerId,
            payment.CreatedAt,
            payment.CompletedAt,
            clientSecret
        );
    }
}
