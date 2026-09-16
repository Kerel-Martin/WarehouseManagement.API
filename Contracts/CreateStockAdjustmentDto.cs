using System.ComponentModel.DataAnnotations;

namespace WarehouseManagement.API.Contracts;

public sealed class CreateStockAdjustmentDto : IValidatableObject
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(-1000, 1000)]
    public int QuantityDelta { get; set; }

    [Required]
    [StringLength(250)]
    public string Reason { get; set; } = string.Empty;

    public DateTime EffectiveAtUtc { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (EffectiveAtUtc > DateTime.UtcNow.AddMinutes(5))
        {
            yield return new ValidationResult(
                "Effective date cannot be in the future.",
                new[] { nameof(EffectiveAtUtc) });
        }
    }
}