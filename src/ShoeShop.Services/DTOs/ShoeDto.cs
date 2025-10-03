using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Services.DTOs;

public class ShoeDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Shoe name is required")]
    [StringLength(100, ErrorMessage = "Shoe name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Brand is required")]
    [StringLength(50, ErrorMessage = "Brand cannot exceed 50 characters")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Cost is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Cost must be greater than 0")]
    public decimal Cost { get; set; }

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [StringLength(255, ErrorMessage = "Image URL cannot exceed 255 characters")]
    [Url(ErrorMessage = "Please provide a valid URL")]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; }

    public List<ShoeColorVariationDto> ColorVariations { get; set; } = new();

    // Calculated properties
    public decimal ProfitMargin => Price - Cost;
    public decimal ProfitMarginPercentage => Cost > 0 ? ((Price - Cost) / Cost) * 100 : 0;
}
