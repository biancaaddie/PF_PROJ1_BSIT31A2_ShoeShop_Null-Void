using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Services.DTOs;

public class PurchaseOrderItemDto
{
    public int Id { get; set; }

    public int PurchaseOrderId { get; set; }

    public int ShoeColorVariationId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity ordered must be at least 1")]
    public int QuantityOrdered { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Quantity received cannot be negative")]
    public int QuantityReceived { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Unit cost must be greater than 0")]
    public decimal UnitCost { get; set; }

    // Navigation/Display properties
    public string ShoeName { get; set; } = string.Empty;
    public string ShoeBrand { get; set; } = string.Empty;
    public string ColorName { get; set; } = string.Empty;
    public string? ColorHexCode { get; set; }

    // Calculated properties
    public int QuantityPending => QuantityOrdered - QuantityReceived;
    public bool IsFullyReceived => QuantityReceived >= QuantityOrdered;
    public decimal TotalCost => QuantityOrdered * UnitCost;
    public decimal ReceivedValue => QuantityReceived * UnitCost;
    public decimal PendingValue => QuantityPending * UnitCost;
    
    public string ReceiptStatus => QuantityReceived switch
    {
        0 => "Not Received",
        var r when r < QuantityOrdered => "Partially Received",
        var r when r >= QuantityOrdered => "Fully Received",
        _ => "Unknown"
    };

    public string StatusBadgeClass => ReceiptStatus switch
    {
        "Not Received" => "badge-warning",
        "Partially Received" => "badge-info",
        "Fully Received" => "badge-success",
        _ => "badge-secondary"
    };
}
