using System.ComponentModel.DataAnnotations;
using DataManagement.Core.Enums;

namespace DataManagement.Core.DTOs;

// Analytics and Dashboard DTOs
public class DashboardDataDTO
{
    public decimal TotalSpent { get; set; }
    public int TotalReceipts { get; set; }
    public decimal AverageReceiptAmount { get; set; }
    public List<StoreSpendingDTO> TopStores { get; set; } = new();
    public List<CategorySpendingDTO> TopCategories { get; set; } = new();
    public List<MonthlySpendingDTO> MonthlySpending { get; set; } = new();
    public List<PaymentMethodAnalysisDTO> PaymentMethodBreakdown { get; set; } = new();
    public List<ReceiptDTO> RecentReceipts { get; set; } = new();
    public SpendingTrendDTO SpendingTrend { get; set; } = new();
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
}

public class StoreSpendingDTO
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int ReceiptCount { get; set; }
    public decimal AverageSpent { get; set; }
    public decimal Percentage { get; set; }
    public DateTime? LastVisit { get; set; }
}

public class MonthlySpendingDTO
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int ReceiptCount { get; set; }
    public decimal AverageSpent { get; set; }
}

public class WeeklySpendingDTO
{
    public int Year { get; set; }
    public int Week { get; set; }
    public DateTime WeekStart { get; set; }
    public DateTime WeekEnd { get; set; }
    public decimal TotalSpent { get; set; }
    public int ReceiptCount { get; set; }
    public decimal AverageSpent { get; set; }
}

public class DayOfWeekSpendingDTO
{
    public DayOfWeek DayOfWeek { get; set; }
    public string DayName { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int ReceiptCount { get; set; }
    public decimal AverageSpent { get; set; }
}

public class HourlySpendingDTO
{
    public int Hour { get; set; }
    public string TimeRange { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int ReceiptCount { get; set; }
    public decimal AverageSpent { get; set; }
}

public class PaymentMethodAnalysisDTO
{
    public PaymentMethod PaymentMethod { get; set; }
    public string PaymentMethodName { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int ReceiptCount { get; set; }
    public decimal AverageSpent { get; set; }
    public decimal Percentage { get; set; }
}

public class TaxAnalysisDTO
{
    public decimal TotalTaxPaid { get; set; }
    public decimal AverageTaxRate { get; set; }
    public decimal TotalTaxableAmount { get; set; }
    public decimal HighestTaxRate { get; set; }
    public decimal LowestTaxRate { get; set; }
    public int TaxableReceipts { get; set; }
    public List<MonthlyTaxDTO> MonthlyTax { get; set; } = new();
}

public class MonthlyTaxDTO
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal TotalTax { get; set; }
    public decimal AverageTaxRate { get; set; }
}

public class DiscountAnalysisDTO
{
    public decimal TotalDiscounts { get; set; }
    public decimal AverageDiscountAmount { get; set; }
    public decimal TotalSavings { get; set; }
    public decimal HighestDiscount { get; set; }
    public int DiscountedReceipts { get; set; }
    public decimal DiscountPercentage { get; set; }
    public List<MonthlyDiscountDTO> MonthlyDiscounts { get; set; } = new();
}

public class MonthlyDiscountDTO
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal TotalDiscounts { get; set; }
    public decimal AverageDiscount { get; set; }
}

public class BudgetComparisonDTO
{
    public decimal BudgetAmount { get; set; }
    public decimal ActualSpent { get; set; }
    public decimal Difference { get; set; }
    public decimal PercentageUsed { get; set; }
    public bool IsOverBudget { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public List<CategoryBudgetDTO> CategoryBreakdown { get; set; } = new();
}

public class CategoryBudgetDTO
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }
    public decimal ActualSpent { get; set; }
    public decimal Difference { get; set; }
    public decimal PercentageUsed { get; set; }
    public bool IsOverBudget { get; set; }
}

public class SpendingForecastDTO
{
    public decimal ProjectedSpending { get; set; }
    public decimal CurrentSpending { get; set; }
    public decimal AverageDailySpending { get; set; }
    public int ForecastDays { get; set; }
    public DateTime ForecastDate { get; set; }
    public List<DailyForecastDTO> DailyForecasts { get; set; } = new();
}

public class DailyForecastDTO
{
    public DateTime Date { get; set; }
    public decimal ProjectedSpending { get; set; }
    public decimal ActualSpending { get; set; }
    public decimal Confidence { get; set; }
}

public class SpendingTrendDTO
{
    public decimal CurrentPeriodSpending { get; set; }
    public decimal PreviousPeriodSpending { get; set; }
    public decimal Change { get; set; }
    public decimal PercentageChange { get; set; }
    public string Trend { get; set; } = string.Empty; // "Increasing", "Decreasing", "Stable"
}

public class ReturnAnalysisDTO
{
    public int TotalReturns { get; set; }
    public decimal TotalReturnAmount { get; set; }
    public decimal ReturnRate { get; set; }
    public decimal AverageReturnAmount { get; set; }
    public List<StoreReturnDTO> TopReturnStores { get; set; } = new();
    public List<ProductReturnDTO> TopReturnProducts { get; set; } = new();
}

public class StoreReturnDTO
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public int ReturnCount { get; set; }
    public decimal ReturnAmount { get; set; }
    public decimal ReturnRate { get; set; }
}

public class ProductReturnDTO
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int ReturnCount { get; set; }
    public decimal ReturnAmount { get; set; }
    public decimal ReturnRate { get; set; }
}

public class PeriodComparisonDTO
{
    public PeriodDataDTO Period1 { get; set; } = new();
    public PeriodDataDTO Period2 { get; set; } = new();
    public decimal SpendingChange { get; set; }
    public decimal PercentageChange { get; set; }
    public int ReceiptCountChange { get; set; }
    public decimal AverageReceiptChange { get; set; }
    public string Trend { get; set; } = string.Empty;
}

public class PeriodDataDTO
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalSpent { get; set; }
    public int ReceiptCount { get; set; }
    public decimal AverageReceiptAmount { get; set; }
    public int UniqueStores { get; set; }
}

public class AnalyticsReportDTO
{
    public DateTime GeneratedAt { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public int? UserId { get; set; }
    public DashboardDataDTO? Summary { get; set; }
    public IEnumerable<CategorySpendingDTO>? CategorySpending { get; set; }
    public IEnumerable<StoreSpendingDTO>? StoreSpending { get; set; }
    public IEnumerable<MonthlySpendingDTO>? MonthlyTrends { get; set; }
    public IEnumerable<PaymentMethodAnalysisDTO>? PaymentMethodAnalysis { get; set; }
    public IEnumerable<ProductSpendingDTO>? TopProducts { get; set; }
    public TaxAnalysisDTO? TaxAnalysis { get; set; }
    public DiscountAnalysisDTO? DiscountAnalysis { get; set; }
    public IEnumerable<TagUsageDTO>? TagUsage { get; set; }
}

public class UserActivityDTO
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public DateTime? LastLoginAt { get; set; }
    public int TotalReceipts { get; set; }
    public decimal TotalSpent { get; set; }
    public DateTime? FirstReceiptDate { get; set; }
    public DateTime? LastReceiptDate { get; set; }
    public int ReceiptsThisMonth { get; set; }
    public decimal SpentThisMonth { get; set; }
    public int TagsCreated { get; set; }
    public int ReceiptsShared { get; set; }
    public List<MonthlySpendingDTO> MonthlyActivity { get; set; } = new();
}

// Additional Analytics DTOs for API Controllers
public class SpendingSummaryDTO
{
    public decimal TotalSpent { get; set; }
    public int TotalReceipts { get; set; }
    public decimal AverageReceiptAmount { get; set; }
    public decimal TotalTax { get; set; }
    public decimal TotalDiscount { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
}