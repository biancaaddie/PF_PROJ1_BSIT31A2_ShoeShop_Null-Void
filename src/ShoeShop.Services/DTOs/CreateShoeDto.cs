using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Services.DTOs;

public class CreateShoeDto
{
    [Required(ErrorMessage = "Shoe name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Shoe name must be between 2 and 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Brand is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Brand must be between 2 and 50 characters")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Cost is required")]
    [Range(0.01, 9999.99, ErrorMessage = "Cost must be between $0.01 and $9,999.99")]
    public decimal Cost { get; set; }

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, 9999.99, ErrorMessage = "Price must be between $0.01 and $9,999.99")]
    public decimal Price { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [StringLength(255, ErrorMessage = "Image URL cannot exceed 255 characters")]
    [Url(ErrorMessage = "Please provide a valid URL")]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    // Validation: Price should be higher than cost
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Price <= Cost)
        {
            yield return new ValidationResult(
                "Price must be higher than cost",
                new[] { nameof(Price) });
        }

        // Business rule: Profit margin should be at least 10%
        if (Cost > 0 && ((Price - Cost) / Cost) < 0.1m)
        {
            yield return new ValidationResult(
                "Price should provide at least 10% profit margin",
                new[] { nameof(Price) });
        }
    }
}
