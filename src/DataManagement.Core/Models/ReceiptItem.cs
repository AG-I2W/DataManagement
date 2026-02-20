namespace DataManagement.Core.Models;

public class ReceiptItem
{
    public int ItemId { get; set; }
    public int ReceiptId { get; set; }
    public int? ProductId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal DiscountAmount { get; set; } = 0;
    public decimal TaxAmount { get; set; } = 0;
    public decimal TaxRate { get; set; } = 0;
    public string? ItemNotes { get; set; }
    public int? LineNumber { get; set; }
    public bool IsReturnItem { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual Receipt Receipt { get; set; } = null!;
    public virtual Product? Product { get; set; }
}