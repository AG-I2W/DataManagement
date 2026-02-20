using System.ComponentModel.DataAnnotations;

namespace DataManagement.Core.DTOs;

// Receipt Item DTOs
public class ReceiptItemDto
{
    public int ItemId { get; set; }
    public int ReceiptId { get; set; }
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TaxRate { get; set; }
    public string? ItemNotes { get; set; }
    public int? LineNumber { get; set; }
    public bool IsReturnItem { get; set; }
}

public class CreateReceiptItemDto
{
    public int? ItemId { get; set; } // Needed for updates
    public int? ProductId { get; set; }

    [Required]
    [StringLength(255)]
    public string ItemName { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal UnitPrice { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal TotalPrice { get; set; }

    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TaxRate { get; set; }

    [StringLength(500)]
    public string? ItemNotes { get; set; }

    public int? LineNumber { get; set; }
    public bool IsReturnItem { get; set; }
}

public class UpdateReceiptItemDto
{
    public int? ItemId { get; set; }
    public int? ProductId { get; set; }
    public string? ItemName { get; set; }
    public decimal? Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? TotalPrice { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal? TaxAmount { get; set; }
    public decimal? TaxRate { get; set; }
    public string? ItemNotes { get; set; }
    public int? LineNumber { get; set; }
    public bool? IsReturnItem { get; set; }
}