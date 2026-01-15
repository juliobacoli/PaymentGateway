using PaymentGateway.Domain.Entities;

namespace PaymentGateway.Domain.Interfaces;

public interface IPaymentRepository
{
    Task<Payment> GetByIdAsync(string id);
    Task<IEnumerable<Payment>> GetByStripePaymentIntentIdAsync(string stripePaymentIntentId);
    Task<Payment> CreateAsync(Payment payment);
    Task UpdateAsync(Payment payment);
}
