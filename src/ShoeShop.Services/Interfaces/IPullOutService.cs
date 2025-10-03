using ShoeShop.Repository.Entities;
using ShoeShop.Services.DTOs;

namespace ShoeShop.Services.Interfaces;

public interface IPullOutService
{
    // Pull-Out Request Management
    Task<StockPullOutDto?> GetPullOutRequestByIdAsync(int id);
    Task<IEnumerable<StockPullOutDto>> GetAllPullOutRequestsAsync();
    Task<IEnumerable<StockPullOutDto>> GetPullOutRequestsByStatusAsync(StockPullOutStatus status);
    Task<IEnumerable<StockPullOutDto>> GetPullOutRequestsByRequestorAsync(string requestedBy);
    Task<IEnumerable<StockPullOutDto>> GetPullOutRequestsByDateRangeAsync(DateTime fromDate, DateTime toDate);
    Task<StockPullOutDto> CreatePullOutRequestAsync(CreateStockPullOutDto createPullOutDto);
    Task<StockPullOutDto> UpdatePullOutRequestAsync(int id, CreateStockPullOutDto updatePullOutDto);
    Task<bool> DeletePullOutRequestAsync(int id);

    // Pull-Out Approval Workflow
    Task<bool> ApprovePullOutRequestAsync(int id, string approvedBy, string? approvalNotes = null);
    Task<bool> RejectPullOutRequestAsync(int id, string rejectedBy, string rejectionReason);
    Task<bool> CompletePullOutRequestAsync(int id, string completedBy, string? completionNotes = null);
    Task<bool> UpdatePullOutStatusAsync(int id, StockPullOutStatus newStatus, string updatedBy, string? notes = null);

    // Business Logic & Queries
    Task<IEnumerable<StockPullOutDto>> GetPendingApprovalsAsync();
    Task<IEnumerable<StockPullOutDto>> GetApprovedPullOutsAsync();
    Task<IEnumerable<StockPullOutDto>> GetCompletedPullOutsAsync();
    Task<IEnumerable<StockPullOutDto>> GetPullOutsByReasonAsync(string reason);
    Task<IEnumerable<StockPullOutDto>> GetPullOutsByShoeIdAsync(int shoeId);
    Task<IEnumerable<StockPullOutDto>> GetPullOutsByColorVariationIdAsync(int colorVariationId);

    // Pull-Out Analytics & Reporting
    Task<PullOutStatisticsDto> GetPullOutStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<IEnumerable<PullOutReasonSummaryDto>> GetPullOutReasonSummaryAsync();
    Task<IEnumerable<TopPullOutItemDto>> GetTopPullOutItemsAsync(int topCount = 10);
    Task<decimal> GetTotalPullOutValueAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<int> GetPullOutCountByReasonAsync(string reason);

    // Validation & Business Rules  
    Task<bool> CanPullOutRequestBeModifiedAsync(int id);
    Task<bool> CanPullOutRequestBeApprovedAsync(int id);
    Task<bool> RequiresApprovalAsync(CreateStockPullOutDto pullOutDto);
    Task<bool> ValidateStockAvailabilityAsync(int colorVariationId, int quantity);
    Task<PullOutImpactDto> CalculatePullOutImpactAsync(CreateStockPullOutDto pullOutDto);

    // Stock Integration
    Task<bool> ProcessStockRemovalAsync(int pullOutId);
    Task<bool> ReverseStockRemovalAsync(int pullOutId, string reversedBy, string reason);
    Task<bool> UpdateStockFromCompletedPullOutAsync(int pullOutId);

    // Audit & History
    Task<IEnumerable<PullOutAuditDto>> GetPullOutAuditHistoryAsync(int pullOutId);
    Task<IEnumerable<StockPullOutDto>> GetPullOutHistoryByItemAsync(int colorVariationId);
    Task<bool> LogPullOutActionAsync(int pullOutId, string action, string performedBy, string? notes = null);

    // Workflow Management
    Task<IEnumerable<StockPullOutDto>> GetPullOutsNeedingAttentionAsync();
    Task<IEnumerable<StockPullOutDto>> GetOverduePullOutsAsync();
    Task<bool> SendPullOutNotificationAsync(int pullOutId, string notificationType);
    Task<WorkflowSummaryDto> GetWorkflowSummaryAsync();
}

// Supporting DTOs for Pull-Out Service
public class PullOutStatisticsDto
{
    public int TotalPullOuts { get; set; }
    public int PendingPullOuts { get; set; }
    public int ApprovedPullOuts { get; set; }
    public int CompletedPullOuts { get; set; }
    public int RejectedPullOuts { get; set; }
    public decimal TotalValueRemoved { get; set; }
    public int TotalQuantityRemoved { get; set; }
    public double AverageProcessingTimeHours { get; set; }
    public string MostCommonReason { get; set; } = string.Empty;
}

public class PullOutReasonSummaryDto
{
    public string Reason { get; set; } = string.Empty;
    public int Count { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalValue { get; set; }
    public decimal Percentage { get; set; }
    public string TrendDirection { get; set; } = "Stable"; // "Increasing", "Decreasing", "Stable"
}

public class TopPullOutItemDto
{
    public int ShoeId { get; set; }
    public int ColorVariationId { get; set; }
    public string ShoeName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string ColorName { get; set; } = string.Empty;
    public int PullOutCount { get; set; }
    public int TotalQuantityPulledOut { get; set; }
    public decimal TotalValue { get; set; }
    public string MostCommonReason { get; set; } = string.Empty;
}

public class PullOutImpactDto
{
    public int ColorVariationId { get; set; }
    public string ShoeName { get; set; } = string.Empty;
    public string ColorName { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int PullOutQuantity { get; set; }
    public int RemainingStock { get; set; }
    public bool WillBeBelowReorderLevel { get; set; }
    public bool WillBeOutOfStock { get; set; }
    public decimal ImpactValue { get; set; }
    public string RiskLevel { get; set; } = string.Empty; // "Low", "Medium", "High", "Critical"
    public List<string> Warnings { get; set; } = new();
}

public class PullOutAuditDto
{
    public int Id { get; set; }
    public int PullOutId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime ActionDate { get; set; }
    public string? Notes { get; set; }
    public string? PreviousStatus { get; set; }
    public string? NewStatus { get; set; }
}

public class WorkflowSummaryDto
{
    public int PendingApprovals { get; set; }
    public int AwaitingCompletion { get; set; }
    public int OverdueRequests { get; set; }
    public int TodaysCompletions { get; set; }
    public int HighValuePending { get; set; } // Pull-outs over $1000
    public int UrgentRequests { get; set; }    // Pending over 24 hours
    public double AverageApprovalTimeHours { get; set; }
    public string WorkloadStatus { get; set; } = "Normal"; // "Light", "Normal", "Heavy", "Critical"
}
