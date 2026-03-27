using PaymentsPortal.API.Models;

namespace PaymentsPortal.API.Models;

public record CreatePaymentRequest
{
    public Guid ClientRequestId { get; init; } = Guid.NewGuid();
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
}

public record UpdatePaymentRequest
{
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
}

public record PaymentResponse
{
    public int Id { get; init; }
    public Guid ClientRequestId { get; init; }
    public string Reference { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }

    public static PaymentResponse FromPayment(Payment p) => new()
    {
        Id = p.Id,
        ClientRequestId = p.ClientRequestId,
        Reference = p.Reference,
        Amount = p.Amount,
        Currency = p.Currency,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt
    };
}
