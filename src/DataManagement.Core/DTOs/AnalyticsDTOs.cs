namespace DataManagement.Core.DTOs;

// Analytics DTOs
public class SpendingSummaryDto
{
    public decimal TotalSpent { get; set; }
    public int TotalReceipts { get; set; }
    public decimal AverageReceiptAmount { get; set; }
    public decimal TotalTax { get; set; }
    public decimal TotalDiscount { get; set; }
    public List<CategorySpendingDto> CategoryBreakdown { get; set; } = new();
    public List<StoreSpendingDto> StoreBreakdown { get; set; } = new();
    public List<MonthlySpendingDto> MonthlyTrends { get; set; } = new();
}

public class CategorySpendingDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int ItemCount { get; set; }
    public decimal Percentage { get; set; }
}

public class StoreSpendingDto
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int ReceiptCount { get; set; }
    public decimal Percentage { get; set; }
    public decimal AverageReceiptAmount { get; set; }
}

public class MonthlySpendingDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int ReceiptCount { get; set; }
    public decimal AverageReceiptAmount { get; set; }
}

public class ImageUploadResultDto
{
    public bool Success { get; set; }
    public string? FilePath { get; set; }
    public string? FileUrl { get; set; }
    public string? ErrorMessage { get; set; }
    public long FileSizeBytes { get; set; }
    public string? ContentType { get; set; }
}