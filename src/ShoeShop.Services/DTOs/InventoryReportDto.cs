using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Services.DTOs;

public class InventoryReportDto
{
    public DateTime ReportDate { get; set; } = DateTime.UtcNow;
    public string ReportType { get; set; } = "Inventory Summary";

    // Overall Inventory Statistics
    public InventoryOverviewDto Overview { get; set; } = new();

    // Low Stock Items
    public List<LowStockItemDto> LowStockItems { get; set; } = new();

    // Brand Performance
    public List<BrandPerformanceDto> BrandPerformance { get; set; } = new();

    // Recent Activities
    public List<RecentActivityDto> RecentActivities { get; set; } = new();

    // Top Performing Items
    public List<TopPerformingItemDto> TopPerformingItems { get; set; } = new();
}

public class InventoryOverviewDto
{
    public int TotalShoes { get; set; }
    public int TotalColorVariations { get; set; }
    public int TotalStockQuantity { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public int ActiveSuppliersCount { get; set; }
    public int PendingOrdersCount { get; set; }
    public int PendingPullOutsCount { get; set; }

    // Calculated properties
    public decimal AverageStockPerVariation => TotalColorVariations > 0 ? (decimal)TotalStockQuantity / TotalColorVariations : 0;
    public decimal LowStockPercentage => TotalColorVariations > 0 ? (decimal)LowStockCount / TotalColorVariations * 100 : 0;
}

public class LowStockItemDto
{
    public int ShoeId { get; set; }
    public int ColorVariationId { get; set; }
    public string ShoeName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string ColorName { get; set; } = string.Empty;
    public string? HexCode { get; set; }
    public int CurrentStock { get; set; }
    public int ReorderLevel { get; set; }
    public int StockDeficit => Math.Max(0, ReorderLevel - CurrentStock);
    public decimal UnitCost { get; set; }
    public decimal ReorderValue => StockDeficit * UnitCost;
    public string UrgencyLevel => CurrentStock == 0 ? "Critical" : 
                                 CurrentStock <= ReorderLevel / 2 ? "High" : "Medium";
}

public class BrandPerformanceDto
{
    public string Brand { get; set; } = string.Empty;
    public int ShoeCount { get; set; }
    public int ColorVariationCount { get; set; }
    public int TotalStock { get; set; }
    public decimal TotalValue { get; set; }
    public int LowStockCount { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal AverageCost { get; set; }
    public decimal AverageProfitMargin => AverageCost > 0 ? ((AveragePrice - AverageCost) / AverageCost) * 100 : 0;
}

public class RecentActivityDto
{
    public string ActivityType { get; set; } = string.Empty; // "Purchase Order", "Stock Pull-Out", "Stock Adjustment"
    public string Description { get; set; } = string.Empty;
    public DateTime ActivityDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ResponsiblePerson { get; set; }
    public string ActivityIcon => ActivityType.ToLower() switch
    {
        "purchase order" => "fas fa-shopping-cart",
        "stock pull-out" => "fas fa-minus-circle",
        "stock adjustment" => "fas fa-edit",
        _ => "fas fa-info-circle"
    };
    
    public string StatusBadgeClass => Status.ToLower() switch
    {
        "completed" or "received" => "badge-success",
        "pending" => "badge-warning",
        "cancelled" or "rejected" => "badge-danger",
        "approved" or "confirmed" => "badge-info",
        _ => "badge-secondary"
    };
}

public class TopPerformingItemDto
{
    public int ShoeId { get; set; }
    public string ShoeName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public int TotalColorVariations { get; set; }
    public int TotalStock { get; set; }
    public decimal TotalValue { get; set; }
    public decimal ProfitMargin { get; set; }
    public int RecentOrders { get; set; } // Orders in last 30 days
    public string PerformanceRating => TotalValue switch
    {
        > 5000 => "Excellent",
        > 2000 => "Good",
        > 1000 => "Average",
        _ => "Low"
    };
}

public class SupplierDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Supplier name is required")]
    [StringLength(100, ErrorMessage = "Supplier name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Please provide a valid email address")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    public string? ContactEmail { get; set; }

    [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
    [Phone(ErrorMessage = "Please provide a valid phone number")]
    public string? ContactPhone { get; set; }

    [StringLength(300, ErrorMessage = "Address cannot exceed 300 characters")]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;

    // Statistics
    public int TotalOrders { get; set; }
    public decimal TotalOrderValue { get; set; }
    public DateTime? LastOrderDate { get; set; }
    public string ReliabilityRating { get; set; } = "Not Rated";
}
