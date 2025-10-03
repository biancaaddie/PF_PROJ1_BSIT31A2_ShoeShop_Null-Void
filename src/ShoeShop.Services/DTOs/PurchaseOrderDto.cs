using System.ComponentModel.DataAnnotations;
using ShoeShop.Repository.Entities;

namespace ShoeShop.Services.DTOs;

public class PurchaseOrderDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Order number is required")]
    [StringLength(50, ErrorMessage = "Order number cannot exceed 50 characters")]
    public string OrderNumber { get; set; } = string.Empty;

    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = string.Empty;

    public string SupplierEmail { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public DateTime? ExpectedDate { get; set; }

    public PurchaseOrderStatus Status { get; set; }

    public string StatusText => Status.ToString();

    [Range(0, double.MaxValue, ErrorMessage = "Total amount cannot be negative")]
    public decimal TotalAmount { get; set; }

    public List<PurchaseOrderItemDto> Items { get; set; } = new();

    // Calculated properties
    public int TotalItemsOrdered => Items.Sum(i => i.QuantityOrdered);
    public int TotalItemsReceived => Items.Sum(i => i.QuantityReceived);
    public int TotalItemsPending => TotalItemsOrdered - TotalItemsReceived;
    public bool IsFullyReceived => TotalItemsReceived == TotalItemsOrdered && TotalItemsOrdered > 0;
    public bool IsOverdue => ExpectedDate.HasValue && ExpectedDate.Value < DateTime.UtcNow && Status != PurchaseOrderStatus.Received && Status != PurchaseOrderStatus.Cancelled;
    public string StatusBadgeClass => Status switch
    {
        PurchaseOrderStatus.Pending => "badge-warning",
        PurchaseOrderStatus.Confirmed => "badge-info", 
        PurchaseOrderStatus.Shipped => "badge-primary",
        PurchaseOrderStatus.Received => "badge-success",
        PurchaseOrderStatus.Cancelled => "badge-danger",
        _ => "badge-secondary"
    };
}
