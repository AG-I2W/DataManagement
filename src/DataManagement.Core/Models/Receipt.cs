namespace DataManagement.Core.Models;

public class Receipt
{
    public int ReceiptId { get; set; }
    public int? StoreId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; } = 0;
    public decimal DiscountAmount { get; set; } = 0;
    public decimal TipAmount { get; set; } = 0;
    public string PaymentMethod { get; set; } = string.Empty;
    public string? ReceiptNumber { get; set; }
    public string? CashierName { get; set; }
    public string? Notes { get; set; }
    public string? ImagePath { get; set; }
    public string? ImageUrl { get; set; }
    public byte[]? ImageData { get; set; }  // Store image as binary data
    public string ReceiptStatus { get; set; } = "PROCESSED";
    public bool IsReturn { get; set; } = false;
    public int? OriginalReceiptId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual Store? Store { get; set; }
    public virtual Receipt? OriginalReceipt { get; set; }
    public virtual ICollection<Receipt> ReturnReceipts { get; set; } = new List<Receipt>();
    public virtual ICollection<ReceiptItem> ReceiptItems { get; set; } = new List<ReceiptItem>();
    public virtual ICollection<UserReceipt> UserReceipts { get; set; } = new List<UserReceipt>();
    public virtual ICollection<ReceiptTag> ReceiptTags { get; set; } = new List<ReceiptTag>();
    public virtual ICollection<ReceiptAudit> ReceiptAudits { get; set; } = new List<ReceiptAudit>();
}