using ShoeShop.Repository.Entities;
using ShoeShop.Services.DTOs;

namespace ShoeShop.Services.Interfaces;

public interface IPurchaseOrderService
{
    // Purchase Order Management
    Task<PurchaseOrderDto?> GetPurchaseOrderByIdAsync(int id);
    Task<PurchaseOrderDto?> GetPurchaseOrderByOrderNumberAsync(string orderNumber);
    Task<IEnumerable<PurchaseOrderDto>> GetAllPurchaseOrdersAsync();
    Task<IEnumerable<PurchaseOrderDto>> GetPurchaseOrdersBySupplierAsync(int supplierId);
    Task<IEnumerable<PurchaseOrderDto>> GetPurchaseOrdersByStatusAsync(PurchaseOrderStatus status);
    Task<PurchaseOrderDto> CreatePurchaseOrderAsync(CreatePurchaseOrderDto createOrderDto);
    Task<PurchaseOrderDto> UpdatePurchaseOrderAsync(int id, CreatePurchaseOrderDto updateOrderDto);
    Task<bool> DeletePurchaseOrderAsync(int id);

    // Order Status Management
    Task<bool> UpdateOrderStatusAsync(int orderId, PurchaseOrderStatus newStatus, string updatedBy);
    Task<bool> ConfirmOrderAsync(int orderId, string confirmedBy);
    Task<bool> CancelOrderAsync(int orderId, string cancelledBy, string reason);
    Task<bool> MarkOrderAsShippedAsync(int orderId, string updatedBy, DateTime? shippedDate = null);

    // Order Receiving Workflow
    Task<bool> ReceiveOrderAsync(int orderId, ReceiveOrderDto receiveOrderDto);
    Task<bool> ReceiveOrderItemAsync(int orderItemId, int quantityReceived, string receivedBy);
    Task<bool> PartialReceiveOrderAsync(int orderId, List<ReceiveOrderItemDto> receivedItems, string receivedBy);
    Task<bool> CompleteOrderReceiptAsync(int orderId, string completedBy);

    // Order Item Management  
    Task<PurchaseOrderItemDto?> GetOrderItemByIdAsync(int id);
    Task<IEnumerable<PurchaseOrderItemDto>> GetOrderItemsByOrderIdAsync(int orderId);
    Task<PurchaseOrderItemDto> AddOrderItemAsync(int orderId, CreatePurchaseOrderItemDto createItemDto);
    Task<PurchaseOrderItemDto> UpdateOrderItemAsync(int itemId, CreatePurchaseOrderItemDto updateItemDto);
    Task<bool> RemoveOrderItemAsync(int itemId);

    // Business Logic & Queries
    Task<IEnumerable<PurchaseOrderDto>> GetPendingOrdersAsync();
    Task<IEnumerable<PurchaseOrderDto>> GetOverdueOrdersAsync();
    Task<IEnumerable<PurchaseOrderDto>> GetRecentOrdersAsync(int days = 30);
    Task<decimal> GetTotalOrderValueAsync(int orderId);
    Task<decimal> CalculateOrderTotalAsync(List<CreatePurchaseOrderItemDto> items);
    
    // Order Analytics
    Task<decimal> GetTotalPendingOrderValueAsync();
    Task<int> GetPendingOrderCountAsync();
    Task<IEnumerable<SupplierOrderSummaryDto>> GetSupplierOrderSummaryAsync();
    Task<OrderStatisticsDto> GetOrderStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null);

    // Validation & Business Rules
    Task<bool> CanOrderBeModifiedAsync(int orderId);
    Task<bool> CanOrderBeCancelledAsync(int orderId);
    Task<bool> IsOrderFullyReceivedAsync(int orderId);
    Task<string> GenerateOrderNumberAsync();
    Task<bool> ValidateOrderAsync(CreatePurchaseOrderDto orderDto);

    // Stock Integration
    Task<bool> UpdateStockFromReceivedOrderAsync(int orderId);
    Task<List<StockImpactDto>> PreviewStockImpactAsync(CreatePurchaseOrderDto orderDto);
}

// Supporting DTOs for Purchase Order Service
public class ReceiveOrderDto
{
    public List<ReceiveOrderItemDto> Items { get; set; } = new();
    public string ReceivedBy { get; set; } = string.Empty;
    public DateTime? ReceiptDate { get; set; }
    public string? Notes { get; set; }
}

public class ReceiveOrderItemDto
{
    public int OrderItemId { get; set; }
    public int QuantityReceived { get; set; }
    public string? Notes { get; set; }
}

public class SupplierOrderSummaryDto
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public decimal TotalOrderValue { get; set; }
    public int PendingOrders { get; set; }
    public decimal PendingOrderValue { get; set; }
    public DateTime? LastOrderDate { get; set; }
    public double AverageDeliveryDays { get; set; }
    public string ReliabilityRating { get; set; } = "Not Rated";
}

public class OrderStatisticsDto
{
    public int TotalOrders { get; set; }
    public decimal TotalOrderValue { get; set; }
    public int CompletedOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal AverageOrderValue { get; set; }
    public double AverageDeliveryDays { get; set; }
    public int OverdueOrders { get; set; }
}

public class StockImpactDto
{
    public int ShoeColorVariationId { get; set; }
    public string ShoeName { get; set; } = string.Empty;
    public string ColorName { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int OrderedQuantity { get; set; }
    public int ProjectedStock { get; set; }
    public bool WillReachReorderLevel { get; set; }
    public string Impact { get; set; } = string.Empty;
}
