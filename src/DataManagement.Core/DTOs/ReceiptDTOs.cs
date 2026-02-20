using System.ComponentModel.DataAnnotations;

namespace DataManagement.Core.DTOs;

// Receipt DTOs
public class ReceiptDto
{
    public int ReceiptId { get; set; }
    public int? StoreId { get; set; }
    public string? StoreName { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TipAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? ReceiptNumber { get; set; }
    public string? CashierName { get; set; }
    public string? Notes { get; set; }
    public string? ImagePath { get; set; }
    public string? ImageUrl { get; set; }
    public byte[]? ImageData { get; set; }  // For returning image data
    public string ReceiptStatus { get; set; } = string.Empty;
    public bool IsReturn { get; set; }
    public int? OriginalReceiptId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<ReceiptItemDto> Items { get; set; } = new();
    public List<TagDto> Tags { get; set; } = new();
}

public class CreateReceiptDto
{
    public int? StoreId { get; set; }
    public int? UserId { get; set; }  // User creating/owning the receipt

    [Required]
    public DateTime PurchaseDate { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal TotalAmount { get; set; }

    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TipAmount { get; set; }

    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;

    [StringLength(100)]
    public string? ReceiptNumber { get; set; }

    [StringLength(100)]
    public string? CashierName { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public bool IsReturn { get; set; }
    public int? OriginalReceiptId { get; set; }
    
    // Image data for upload
    public byte[]? ImageData { get; set; }
    public string? ImageFileName { get; set; }

    public List<CreateReceiptItemDto> Items { get; set; } = new();
    public List<int> TagIds { get; set; } = new();
}

public class UpdateReceiptDto
{
    public int? StoreId { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? TotalAmount { get; set; }
    public decimal? SubtotalAmount { get; set; }
    public decimal? TaxAmount { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal? TipAmount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? CashierName { get; set; }
    public string? Notes { get; set; }
    public string? ReceiptStatus { get; set; }
    public bool? IsReturn { get; set; }
    public List<UpdateReceiptItemDto>? Items { get; set; }
    public List<int>? TagIds { get; set; }
    public byte[]? ImageData { get; set; }  // Store image as binary data
    public string? ImageFileName { get; set; }  // Original filename
}

public class ShareReceiptDto
{
    [Required]
    public List<int> UserIds { get; set; } = new();

    [StringLength(50)]
    public string RelationshipType { get; set; } = "VIEWER";

    public bool CanEdit { get; set; } = false;
    public bool CanDelete { get; set; } = false;

    [StringLength(500)]
    public string? Notes { get; set; }
}