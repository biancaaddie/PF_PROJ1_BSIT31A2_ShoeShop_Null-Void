using ShoeShop.Services.DTOs;

namespace ShoeShop.Services.Interfaces;

public interface IReportService
{
    // Dashboard Reports
    Task<InventoryReportDto> GenerateInventoryReportAsync();
    Task<InventoryOverviewDto> GetInventoryOverviewAsync();
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();

    // Inventory Analytics Reports
    Task<IEnumerable<LowStockItemDto>> GetLowStockReportAsync();
    Task<IEnumerable<BrandPerformanceDto>> GetBrandPerformanceReportAsync();
    Task<IEnumerable<TopPerformingItemDto>> GetTopPerformingItemsReportAsync(int topCount = 10);
    Task<StockValuationReportDto> GetStockValuationReportAsync();
    Task<TurnoverAnalysisDto> GetInventoryTurnoverAnalysisAsync();

    // Purchase Order Reports
    Task<PurchaseOrderSummaryReportDto> GetPurchaseOrderSummaryReportAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<IEnumerable<SupplierOrderSummaryDto>> GetSupplierPerformanceReportAsync();
    Task<OrderAnalyticsDto> GetOrderAnalyticsReportAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<IEnumerable<PurchaseOrderDto>> GetOverdueOrdersReportAsync();

    // Pull-Out Reports
    Task<PullOutSummaryReportDto> GetPullOutSummaryReportAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<IEnumerable<PullOutReasonSummaryDto>> GetPullOutReasonAnalysisReportAsync();
    Task<IEnumerable<TopPullOutItemDto>> GetTopPullOutItemsReportAsync(int topCount = 10);
    Task<PullOutTrendDto> GetPullOutTrendsReportAsync();

    // Financial Reports
    Task<FinancialSummaryReportDto> GetFinancialSummaryReportAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<ProfitabilityReportDto> GetProfitabilityReportAsync();
    Task<CostAnalysisReportDto> GetCostAnalysisReportAsync();
    Task<ROIReportDto> GetROIReportAsync();

    // Operational Reports
    Task<OperationalEfficiencyReportDto> GetOperationalEfficiencyReportAsync();
    Task<WorkflowPerformanceReportDto> GetWorkflowPerformanceReportAsync();
    Task<AlertsSummaryReportDto> GetAlertsSummaryReportAsync();

    // Custom Reports
    Task<CustomReportDto> GenerateCustomReportAsync(CustomReportRequestDto request);
    Task<byte[]> ExportReportToCsvAsync(string reportType, Dictionary<string, object>? parameters = null);
    Task<byte[]> ExportReportToExcelAsync(string reportType, Dictionary<string, object>? parameters = null);
    Task<byte[]> ExportReportToPdfAsync(string reportType, Dictionary<string, object>? parameters = null);

    // Historical & Trend Analysis
    Task<HistoricalTrendsDto> GetHistoricalTrendsAsync(DateTime fromDate, DateTime toDate);
    Task<SeasonalAnalysisDto> GetSeasonalAnalysisAsync();
    Task<ForecastingDto> GetInventoryForecastAsync(int daysAhead = 30);

    // Comparison Reports
    Task<PeriodComparisonDto> ComparePeriodPerformanceAsync(DateTime period1Start, DateTime period1End, DateTime period2Start, DateTime period2End);
    Task<SupplierComparisonDto> CompareSupplierPerformanceAsync();
    Task<BrandComparisonDto> CompareBrandPerformanceAsync();
}

// Supporting DTOs for Report Service
public class AlertsSummaryDto
{
    public int CriticalAlerts { get; set; }
    public int WarningAlerts { get; set; }
    public int InfoAlerts { get; set; }
    public List<AlertDto> RecentAlerts { get; set; } = new();
}

public class AlertDto
{
    public string AlertType { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public DateTime AlertDate { get; set; }
    public bool IsAcknowledged { get; set; }
    public string? AcknowledgedBy { get; set; }
}

public class DashboardSummaryDto
{
    public InventoryOverviewDto InventoryOverview { get; set; } = new();
    public List<LowStockItemDto> CriticalLowStock { get; set; } = new();
    public List<RecentActivityDto> RecentActivities { get; set; } = new();
    public List<PurchaseOrderDto> PendingOrders { get; set; } = new();
    public List<StockPullOutDto> PendingApprovals { get; set; } = new();
    public AlertsSummaryDto Alerts { get; set; } = new();
}

public class StockValuationReportDto
{
    public decimal TotalInventoryValue { get; set; }
    public decimal TotalCostValue { get; set; }
    public decimal PotentialProfit { get; set; }
    public List<BrandValuationDto> BrandBreakdown { get; set; } = new();
    public List<CategoryValuationDto> CategoryBreakdown { get; set; } = new();
    public DateTime ReportDate { get; set; }
}

public class BrandValuationDto
{
    public string Brand { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public decimal TotalValue { get; set; }
    public decimal AverageValue { get; set; }
    public decimal PercentageOfTotal { get; set; }
}

public class CategoryValuationDto
{
    public string Category { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public decimal TotalValue { get; set; }
    public decimal PercentageOfTotal { get; set; }
}

public class TurnoverAnalysisDto
{
    public double AverageTurnoverRate { get; set; }
    public List<ItemTurnoverDto> SlowMovingItems { get; set; } = new();
    public List<ItemTurnoverDto> FastMovingItems { get; set; } = new();
    public Dictionary<string, double> BrandTurnoverRates { get; set; } = new();
}

public class ItemTurnoverDto
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public double TurnoverRate { get; set; }
    public int DaysOfSupply { get; set; }
    public string TurnoverRating { get; set; } = string.Empty;
}

public class PurchaseOrderSummaryReportDto
{
    public int TotalOrders { get; set; }
    public decimal TotalValue { get; set; }
    public int CompletedOrders { get; set; }
    public int PendingOrders { get; set; }
    public decimal AverageOrderValue { get; set; }
    public double AverageDeliveryDays { get; set; }
    public List<MonthlyOrderSummaryDto> MonthlyBreakdown { get; set; } = new();
}

public class MonthlyOrderSummaryDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal TotalValue { get; set; }
    public decimal AverageValue { get; set; }
}

public class OrderAnalyticsDto
{
    public OrderStatisticsDto Statistics { get; set; } = new();
    public List<SupplierOrderSummaryDto> SupplierPerformance { get; set; } = new();
    public List<OrderTrendDto> Trends { get; set; } = new();
}

public class OrderTrendDto
{
    public DateTime Date { get; set; }
    public int OrderCount { get; set; }
    public decimal OrderValue { get; set; }
    public string TrendDirection { get; set; } = "Stable";
}

public class PullOutSummaryReportDto
{
    public PullOutStatisticsDto Statistics { get; set; } = new();
    public List<PullOutReasonSummaryDto> ReasonBreakdown { get; set; } = new();
    public List<MonthlyPullOutSummaryDto> MonthlyBreakdown { get; set; } = new();
}

public class MonthlyPullOutSummaryDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public int PullOutCount { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalValue { get; set; }
}

public class PullOutTrendDto
{
    public List<TrendDataPoint> QuantityTrend { get; set; } = new();
    public List<TrendDataPoint> ValueTrend { get; set; } = new();
    public List<ReasonTrendDto> ReasonTrends { get; set; } = new();
    public string OverallTrend { get; set; } = "Stable";
}

public class TrendDataPoint
{
    public DateTime Date { get; set; }
    public decimal Value { get; set; }
}

public class ReasonTrendDto
{
    public string Reason { get; set; } = string.Empty;
    public List<TrendDataPoint> Trend { get; set; } = new();
    public string Direction { get; set; } = "Stable";
}

public class FinancialSummaryReportDto
{
    public decimal TotalInventoryValue { get; set; }
    public decimal TotalOrdersValue { get; set; }
    public decimal TotalPullOutsValue { get; set; }
    public decimal NetInventoryChange { get; set; }
    public decimal PotentialRevenue { get; set; }
    public decimal PotentialProfit { get; set; }
    public List<FinancialTrendDto> MonthlyTrends { get; set; } = new();
}

public class FinancialTrendDto
{
    public DateTime Period { get; set; }
    public decimal InventoryValue { get; set; }
    public decimal OrdersValue { get; set; }
    public decimal PullOutsValue { get; set; }
    public decimal NetChange { get; set; }
}

public class ProfitabilityReportDto
{
    public decimal TotalCost { get; set; }
    public decimal TotalSellingPrice { get; set; }
    public decimal TotalPotentialProfit { get; set; }
    public decimal AverageProfitMargin { get; set; }
    public List<BrandProfitabilityDto> BrandProfitability { get; set; } = new();
    public List<ItemProfitabilityDto> TopProfitableItems { get; set; } = new();
}

public class BrandProfitabilityDto
{
    public string Brand { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public decimal TotalSellingPrice { get; set; }
    public decimal TotalProfit { get; set; }
    public decimal ProfitMargin { get; set; }
}

public class ItemProfitabilityDto
{
    public int ShoeId { get; set; }
    public string ShoeName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public decimal Price { get; set; }
    public decimal Profit { get; set; }
    public decimal ProfitMargin { get; set; }
    public int StockQuantity { get; set; }
    public decimal TotalPotentialProfit { get; set; }
}

public class CostAnalysisReportDto
{
    public decimal TotalInventoryCost { get; set; }
    public decimal AverageCostPerItem { get; set; }
    public decimal MedianCostPerItem { get; set; }
    public List<CostRangeDto> CostDistribution { get; set; } = new();
    public List<BrandCostAnalysisDto> BrandCostAnalysis { get; set; } = new();
}

public class CostRangeDto
{
    public decimal MinCost { get; set; }
    public decimal MaxCost { get; set; }
    public string Range { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public decimal TotalValue { get; set; }
    public decimal Percentage { get; set; }
}

public class BrandCostAnalysisDto
{
    public string Brand { get; set; } = string.Empty;
    public decimal AverageCost { get; set; }
    public decimal MinCost { get; set; }
    public decimal MaxCost { get; set; }
    public decimal TotalCost { get; set; }
    public int ItemCount { get; set; }
}

public class ROIReportDto
{
    public decimal TotalInvestment { get; set; }
    public decimal CurrentValue { get; set; }
    public decimal ROI { get; set; }
    public List<BrandROIDto> BrandROI { get; set; } = new();
    public List<MonthlyROIDto> MonthlyROI { get; set; } = new();
}

public class BrandROIDto
{
    public string Brand { get; set; } = string.Empty;
    public decimal Investment { get; set; }
    public decimal CurrentValue { get; set; }
    public decimal ROI { get; set; }
    public string Performance { get; set; } = string.Empty;
}

public class MonthlyROIDto
{
    public DateTime Month { get; set; }
    public decimal Investment { get; set; }
    public decimal Returns { get; set; }
    public decimal ROI { get; set; }
}

public class OperationalEfficiencyReportDto
{
    public double InventoryTurnover { get; set; }
    public double AverageOrderProcessingDays { get; set; }
    public double AveragePullOutProcessingHours { get; set; }
    public double StockAccuracy { get; set; }
    public int AutomationLevel { get; set; }
    public List<EfficiencyMetricDto> KeyMetrics { get; set; } = new();
}

public class EfficiencyMetricDto
{
    public string MetricName { get; set; } = string.Empty;
    public decimal CurrentValue { get; set; }
    public decimal TargetValue { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // "Good", "Warning", "Poor"
    public string Trend { get; set; } = "Stable";
}

public class WorkflowPerformanceReportDto
{
    public WorkflowSummaryDto PullOutWorkflow { get; set; } = new();
    public OrderWorkflowDto OrderWorkflow { get; set; } = new();
    public List<WorkflowBottleneckDto> Bottlenecks { get; set; } = new();
}

public class OrderWorkflowDto
{
    public int PendingOrders { get; set; }
    public int ProcessingOrders { get; set; }
    public int OverdueOrders { get; set; }
    public double AverageProcessingTime { get; set; }
    public string WorkflowHealth { get; set; } = "Good";
}

public class WorkflowBottleneckDto
{
    public string WorkflowStep { get; set; } = string.Empty;
    public int QueuedItems { get; set; }
    public double AverageWaitTime { get; set; }
    public string Severity { get; set; } = "Low";
    public string Recommendation { get; set; } = string.Empty;
}

public class AlertsSummaryReportDto
{
    public int CriticalAlerts { get; set; }
    public int WarningAlerts { get; set; }
    public int InfoAlerts { get; set; }
    public List<AlertDto> RecentAlerts { get; set; } = new();
}

public class CustomReportRequestDto
{
    public string ReportType { get; set; } = string.Empty;
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public List<string> SelectedBrands { get; set; } = new();
    public List<string> SelectedSuppliers { get; set; } = new();
    public Dictionary<string, object> Parameters { get; set; } = new();
    public string OutputFormat { get; set; } = "JSON"; // "JSON", "CSV", "Excel", "PDF"
}

public class CustomReportDto
{
    public string ReportName { get; set; } = string.Empty;
    public DateTime GeneratedDate { get; set; }
    public Dictionary<string, object> Data { get; set; } = new();
    public List<string> Columns { get; set; } = new();
    public int TotalRecords { get; set; }
}

public class HistoricalTrendsDto
{
    public List<TrendDataPoint> InventoryValueTrend { get; set; } = new();
    public List<TrendDataPoint> StockQuantityTrend { get; set; } = new();
    public List<TrendDataPoint> OrderValueTrend { get; set; } = new();
    public List<TrendDataPoint> PullOutValueTrend { get; set; } = new();
}

public class SeasonalAnalysisDto
{
    public Dictionary<string, decimal> SeasonalOrderPatterns { get; set; } = new();
    public Dictionary<string, decimal> SeasonalPullOutPatterns { get; set; } = new();
    public Dictionary<string, decimal> SeasonalStockPatterns { get; set; } = new();
    public List<SeasonalRecommendationDto> Recommendations { get; set; } = new();
}

public class SeasonalRecommendationDto
{
    public string Season { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public decimal ImpactValue { get; set; }
}

public class ForecastingDto
{
    public List<ForecastDataPoint> InventoryForecast { get; set; } = new();
    public List<ForecastDataPoint> OrderForecast { get; set; } = new();
    public List<ForecastDataPoint> PullOutForecast { get; set; } = new();
    public decimal ConfidenceLevel { get; set; }
}

public class ForecastDataPoint
{
    public DateTime Date { get; set; }
    public decimal PredictedValue { get; set; }
    public decimal LowerBound { get; set; }
    public decimal UpperBound { get; set; }
}

public class PeriodComparisonDto
{
    public DateTime Period1Start { get; set; }
    public DateTime Period1End { get; set; }
    public DateTime Period2Start { get; set; }
    public DateTime Period2End { get; set; }
    public ComparisonMetricsDto Comparison { get; set; } = new();
}

public class ComparisonMetricsDto
{
    public decimal InventoryValueChange { get; set; }
    public decimal OrderValueChange { get; set; }
    public decimal PullOutValueChange { get; set; }
    public decimal ProfitabilityChange { get; set; }
    public string OverallTrend { get; set; } = "Stable";
}

public class SupplierComparisonDto
{
    public List<SupplierPerformanceComparisonDto> SupplierComparisons { get; set; } = new();
    public string BestPerformingSupplier { get; set; } = string.Empty;
    public string FastestSupplier { get; set; } = string.Empty;
    public string MostReliableSupplier { get; set; } = string.Empty;
}

public class SupplierPerformanceComparisonDto
{
    public string SupplierName { get; set; } = string.Empty;
    public decimal TotalOrderValue { get; set; }
    public double AverageDeliveryDays { get; set; }
    public double OnTimeDeliveryRate { get; set; }
    public int TotalOrders { get; set; }
    public string ReliabilityRating { get; set; } = string.Empty;
    public decimal CostEfficiency { get; set; }
}

public class BrandComparisonDto
{
    public List<BrandPerformanceComparisonDto> BrandComparisons { get; set; } = new();
    public string TopPerformingBrand { get; set; } = string.Empty;
    public string MostProfitableBrand { get; set; } = string.Empty;
    public string FastestMovingBrand { get; set; } = string.Empty;
}

public class BrandPerformanceComparisonDto
{
    public string Brand { get; set; } = string.Empty;
    public decimal TotalValue { get; set; }
    public decimal AverageProfitMargin { get; set; }
    public double TurnoverRate { get; set; }
    public int TotalItems { get; set; }
    public int LowStockItems { get; set; }
    public decimal MarketShare { get; set; }
}
