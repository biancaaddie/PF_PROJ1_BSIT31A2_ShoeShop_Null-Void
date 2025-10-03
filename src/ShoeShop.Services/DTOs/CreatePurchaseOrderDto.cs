using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Services.DTOs;

public class CreatePurchaseOrderDto : IValidatableObject
{
    [Required(ErrorMessage = "Supplier is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid supplier")]
    public int SupplierId { get; set; }

    [DataType(DataType.Date)]
    public DateTime? ExpectedDate { get; set; }

    [Required(ErrorMessage = "At least one item is required")]
    [MinLength(1, ErrorMessage = "Order must contain at least one item")]
    public List<CreatePurchaseOrderItemDto> Items { get; set; } = new();

    public string? Notes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Validate expected date is in the future
        if (ExpectedDate.HasValue && ExpectedDate.Value.Date <= DateTime.UtcNow.Date)
        {
            yield return new ValidationResult(
                "Expected delivery date must be in the future",
                new[] { nameof(ExpectedDate) });
        }

        // Validate expected date is not too far in the future (business rule: max 1 year)
        if (ExpectedDate.HasValue && ExpectedDate.Value.Date > DateTime.UtcNow.AddYears(1))
        {
            yield return new ValidationResult(
                "Expected delivery date cannot be more than 1 year in the future",
                new[] { nameof(ExpectedDate) });
        }

        // Validate items
        if (Items?.Any() == true)
        {
            var duplicateVariationIds = Items
                .GroupBy(i => i.ShoeColorVariationId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateVariationIds.Any())
            {
                yield return new ValidationResult(
                    "Cannot have duplicate items in the same order",
                    new[] { nameof(Items) });
            }

            // Validate total order value is reasonable (business rule: min $10, max $100,000)
            var totalValue = Items.Sum(i => i.Quantity * i.UnitCost);
            if (totalValue < 10)
            {
                yield return new ValidationResult(
                    "Order total must be at least $10.00",
                    new[] { nameof(Items) });
            }

            if (totalValue > 100000)
            {
                yield return new ValidationResult(
                    "Order total cannot exceed $100,000.00",
                    new[] { nameof(Items) });
            }
        }
    }
}

public class CreatePurchaseOrderItemDto
{
    [Required(ErrorMessage = "Shoe color variation is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid shoe color variation")]
    public int ShoeColorVariationId { get; set; }

    [Required(ErrorMessage = "Quantity is required")]
    [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Unit cost is required")]
    [Range(0.01, 9999.99, ErrorMessage = "Unit cost must be between $0.01 and $9,999.99")]
    public decimal UnitCost { get; set; }

    // Display properties (will be populated by service)
    public string? ShoeName { get; set; }
    public string? ColorName { get; set; }
    public decimal TotalCost => Quantity * UnitCost;
}
