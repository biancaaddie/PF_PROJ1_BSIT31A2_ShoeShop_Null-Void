using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Services.DTOs;

public class ShoeColorVariationDto
{
    public int Id { get; set; }

    public int ShoeId { get; set; }

    [Required(ErrorMessage = "Color name is required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Color name must be between 2 and 30 characters")]
    public string ColorName { get; set; } = string.Empty;

    [StringLength(7, MinimumLength = 7, ErrorMessage = "Hex code must be exactly 7 characters (e.g., #FF0000)")]
    [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Hex code must be in format #RRGGBB")]
    public string? HexCode { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
    public int StockQuantity { get; set; }

    [Range(0, 1000, ErrorMessage = "Reorder level must be between 0 and 1000")]
    public int ReorderLevel { get; set; } = 5;

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public string ShoeName { get; set; } = string.Empty;
    public string ShoeBrand { get; set; } = string.Empty;

    // Calculated properties
    public bool IsLowStock => StockQuantity <= ReorderLevel;
    public bool IsOutOfStock => StockQuantity == 0;
    public string StockStatus => IsOutOfStock ? "Out of Stock" : 
                                IsLowStock ? "Low Stock" : "In Stock";
}
