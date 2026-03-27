using System.ComponentModel.DataAnnotations;

namespace PaymentsPortal.API.Models;

public class Payment
{
    public int Id { get; set; }

    [Required]
    public Guid ClientRequestId { get; set; }

    [Required]
    public string Reference { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public string Currency { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
