using PaymentGateway.Domain.Entities;
using PaymentGateway.Domain.Interfaces;
using System.Collections.Concurrent;

namespace PaymentGateway.Infrastructure.Repositories;

public class InMemoryPaymentRepository : IPaymentRepository
{
    private readonly ConcurrentDictionary<string, Payment> _payments = new();

    public Task<Payment> GetByIdAsync(string id)
    {
        _payments.TryGetValue(id, out var payment);
        return Task.FromResult(payment);
    }

    public Task<IEnumerable<Payment>> GetByStripePaymentIntentIdAsync(string stripePaymentIntentId)
    {
        var payments = _payments.Values
            .Where(p => p.StripePaymentIntentId == stripePaymentIntentId)
            .ToList();

        return Task.FromResult<IEnumerable<Payment>>(payments);
    }

    public Task<Payment> CreateAsync(Payment payment)
    {
        _payments.TryAdd(payment.Id, payment);
        return Task.FromResult(payment);
    }

    public Task UpdateAsync(Payment payment)
    {
        _payments[payment.Id] = payment;
        return Task.CompletedTask;
    }
}
