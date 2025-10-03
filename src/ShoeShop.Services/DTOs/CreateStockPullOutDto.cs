using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Services.DTOs;

public class CreateStockPullOutDto : IValidatableObject
{
    [Required(ErrorMessage = "Shoe color variation is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid shoe color variation")]
    public int ShoeColorVariationId { get; set; }

    [Required(ErrorMessage = "Quantity is required")]
    [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Reason is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Reason must be between 3 and 100 characters")]
    public string Reason { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Reason details cannot exceed 500 characters")]
    public string? ReasonDetails { get; set; }

    [Required(ErrorMessage = "Requested by is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Requested by must be between 2 and 100 characters")]
    public string RequestedBy { get; set; } = string.Empty;

    // These will be populated by the service for validation
    public int? CurrentStockQuantity { get; set; }
    public string? ShoeName { get; set; }
    public string? ColorName { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Validate quantity doesn't exceed current stock
        if (CurrentStockQuantity.HasValue && Quantity > CurrentStockQuantity.Value)
        {
            yield return new ValidationResult(
                $"Cannot pull out {Quantity} items. Only {CurrentStockQuantity.Value} available in stock.",
                new[] { nameof(Quantity) });
        }

        // Business rule: Large pull-outs (>50 items) require detailed reason
        if (Quantity > 50 && string.IsNullOrWhiteSpace(ReasonDetails))
        {
            yield return new ValidationResult(
                "Pull-out requests for more than 50 items require detailed explanation",
                new[] { nameof(ReasonDetails) });
        }

        // Business rule: Validate common reasons
        var validReasons = new[] 
        { 
            "damaged", "customer return", "promotional", "quality control", 
            "theft", "loss", "expired", "defective", "sample", "donation" 
        };
        
        if (!validReasons.Any(vr => Reason.ToLower().Contains(vr)))
        {
            yield return new ValidationResult(
                "Please provide a specific reason (e.g., Damaged, Customer Return, Promotional, Quality Control, etc.)",
                new[] { nameof(Reason) });
        }

        // Business rule: Cannot pull out more than 25% of current stock at once (except for damaged goods)
        if (CurrentStockQuantity.HasValue && CurrentStockQuantity.Value > 0)
        {
            var percentageOfStock = (decimal)Quantity / CurrentStockQuantity.Value;
            if (percentageOfStock > 0.25m && !Reason.ToLower().Contains("damaged"))
            {
                yield return new ValidationResult(
                    $"Cannot pull out more than 25% of current stock ({CurrentStockQuantity.Value * 0.25:F0} items) unless for damaged goods",
                    new[] { nameof(Quantity) });
            }
        }
    }
}
