using Microsoft.EntityFrameworkCore;
using PaymentsPortal.API.Data;
using PaymentsPortal.API.Models;

namespace PaymentsPortal.API.Services;

public interface IPaymentService
{
    Task<IEnumerable<PaymentResponse>> GetAllAsync();
    Task<PaymentResponse?> GetByIdAsync(int id);
    Task<(PaymentResponse payment, bool isNew)> CreateAsync(CreatePaymentRequest request);
    Task<PaymentResponse?> UpdateAsync(int id, UpdatePaymentRequest request);
    Task<bool> DeleteAsync(int id);
}

public class PaymentService : IPaymentService
{
    private readonly PaymentsDbContext _db;
    private static readonly string[] ValidCurrencies = ["USD", "EUR", "INR", "GBP"];

    public PaymentService(PaymentsDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<PaymentResponse>> GetAllAsync()
    {
        var payments = await _db.Payments.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return payments.Select(PaymentResponse.FromPayment);
    }

    public async Task<PaymentResponse?> GetByIdAsync(int id)
    {
        var payment = await _db.Payments.FindAsync(id);
        return payment is null ? null : PaymentResponse.FromPayment(payment);
    }

    public async Task<(PaymentResponse payment, bool isNew)> CreateAsync(CreatePaymentRequest request)
    {
        // Idempotency: same clientRequestId -> return existing
        var existing = await _db.Payments
            .FirstOrDefaultAsync(p => p.ClientRequestId == request.ClientRequestId);
        if (existing is not null)
            return (PaymentResponse.FromPayment(existing), false);

        if (!ValidCurrencies.Contains(request.Currency.ToUpper()))
            throw new ArgumentException($"Currency must be one of: {string.Join(", ", ValidCurrencies)}");

        if (request.Amount <= 0)
            throw new ArgumentException("Amount must be greater than 0");

        var reference = await GenerateReferenceAsync();

        var payment = new Payment
        {
            ClientRequestId = request.ClientRequestId,
            Reference = reference,
            Amount = request.Amount,
            Currency = request.Currency.ToUpper(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();
        return (PaymentResponse.FromPayment(payment), true);
    }

    public async Task<PaymentResponse?> UpdateAsync(int id, UpdatePaymentRequest request)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment is null) return null;

        if (!ValidCurrencies.Contains(request.Currency.ToUpper()))
            throw new ArgumentException($"Currency must be one of: {string.Join(", ", ValidCurrencies)}");

        if (request.Amount <= 0)
            throw new ArgumentException("Amount must be greater than 0");

        payment.Amount = request.Amount;
        payment.Currency = request.Currency.ToUpper();
        payment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return PaymentResponse.FromPayment(payment);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment is null) return false;

        _db.Payments.Remove(payment);
        await _db.SaveChangesAsync();
        return true;
    }

    private async Task<string> GenerateReferenceAsync()
    {
        var today = DateTime.UtcNow.ToString("yyyyMMdd");
        var prefix = $"PAY-{today}-";

        var count = await _db.Payments
            .CountAsync(p => p.Reference.StartsWith(prefix));

        return $"{prefix}{(count + 1):D4}";
    }
}
