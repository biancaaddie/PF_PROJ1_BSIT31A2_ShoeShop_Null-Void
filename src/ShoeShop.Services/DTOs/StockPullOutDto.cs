using System.ComponentModel.DataAnnotations;
using ShoeShop.Repository.Entities;

namespace ShoeShop.Services.DTOs;

public class StockPullOutDto
{
    public int Id { get; set; }

    public int ShoeColorVariationId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Reason is required")]
    [StringLength(100, ErrorMessage = "Reason cannot exceed 100 characters")]
    public string Reason { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Reason details cannot exceed 500 characters")]
    public string? ReasonDetails { get; set; }

    [Required(ErrorMessage = "Requested by is required")]
    [StringLength(100, ErrorMessage = "Requested by cannot exceed 100 characters")]
    public string RequestedBy { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Approved by cannot exceed 100 characters")]
    public string? ApprovedBy { get; set; }

    public DateTime PullOutDate { get; set; }

    public StockPullOutStatus Status { get; set; }

    public string StatusText => Status.ToString();

    // Navigation/Display properties
    public string ShoeName { get; set; } = string.Empty;
    public string ShoeBrand { get; set; } = string.Empty;
    public string ColorName { get; set; } = string.Empty;
    public string? ColorHexCode { get; set; }
    public int CurrentStockQuantity { get; set; }

    // Calculated properties
    public bool RequiresApproval => Quantity > 10; // Business rule: quantities over 10 need approval
    public bool IsApproved => Status == StockPullOutStatus.Approved || Status == StockPullOutStatus.Completed;
    public bool CanBeCompleted => Status == StockPullOutStatus.Approved && CurrentStockQuantity >= Quantity;
    public string UrgencyLevel => Status == StockPullOutStatus.Pending && 
                                 DateTime.UtcNow.Subtract(PullOutDate).TotalHours > 24 ? "High" : "Normal";

    public string StatusBadgeClass => Status switch
    {
        StockPullOutStatus.Pending => "badge-warning",
        StockPullOutStatus.Approved => "badge-info",
        StockPullOutStatus.Completed => "badge-success",
        StockPullOutStatus.Rejected => "badge-danger",
        _ => "badge-secondary"
    };

    public string ReasonBadgeClass => Reason.ToLower() switch
    {
        "damaged" => "badge-danger",
        "customer return" or "return" => "badge-warning",
        "promotional" => "badge-info",
        "quality control" => "badge-primary",
        "theft" or "loss" => "badge-dark",
        _ => "badge-secondary"
    };
}
