using System.ComponentModel.DataAnnotations;
using DataManagement.Core.Enums;

namespace DataManagement.Core.DTOs;

// Additional User DTOs for the controllers
public class UserDTO
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

public class CreateUserDTO
{
    [Required]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    [Phone]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }
}

public class UpdateUserDTO
{
    [EmailAddress]
    [StringLength(255)]
    public string? Email { get; set; }

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    [Phone]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }
}

public class LoginDTO
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDTO
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime LoginTime { get; set; }
}

public class ChangePasswordDTO
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string NewPassword { get; set; } = string.Empty;
}

// Receipt DTOs
public class ReceiptDTO
{
    public int Id { get; set; }
    public int ReceiptId { get; set; }
    public int? StoreId { get; set; }
    public string? StoreName { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TipAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? CashierName { get; set; }
    public string? Notes { get; set; }
    public string? ImagePath { get; set; }
    public string? ImageUrl { get; set; }
    public ReceiptStatus ReceiptStatus { get; set; }
    public bool IsReturn { get; set; }
    public int? OriginalReceiptId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateReceiptDTO
{
    public int? StoreId { get; set; }
    
    [Required]
    public DateTime PurchaseDate { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal TotalAmount { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal SubtotalAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal TaxAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal DiscountAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal TipAmount { get; set; }
    
    [Required]
    public PaymentMethod PaymentMethod { get; set; }
    
    [StringLength(100)]
    public string? ReceiptNumber { get; set; }
    
    [StringLength(100)]
    public string? CashierName { get; set; }
    
    [StringLength(1000)]
    public string? Notes { get; set; }
    
    public string? ImagePath { get; set; }
    public string? ImageUrl { get; set; }
    
    public ReceiptStatus Status { get; set; } = ReceiptStatus.PROCESSED;
    public bool IsReturn { get; set; }
    public int? OriginalReceiptId { get; set; }
}

public class UpdateReceiptDTO
{
    public int? StoreId { get; set; }
    public DateTime? PurchaseDate { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? TotalAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? SubtotalAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? TaxAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? DiscountAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? TipAmount { get; set; }
    
    public PaymentMethod? PaymentMethod { get; set; }
    
    [StringLength(100)]
    public string? ReceiptNumber { get; set; }
    
    [StringLength(100)]
    public string? CashierName { get; set; }
    
    [StringLength(1000)]
    public string? Notes { get; set; }
    
    public string? ImagePath { get; set; }
    public string? ImageUrl { get; set; }
    public ReceiptStatus? ReceiptStatus { get; set; }
    public bool? IsReturn { get; set; }
    
    // Tag IDs for many-to-many relationship
    public List<int>? TagIds { get; set; }
    
    // Image data for receipt upload
    public byte[]? ImageData { get; set; }
    public string? ImageFileName { get; set; }
}

public class ReceiptDetailDTO
{
    public int ReceiptId { get; set; }
    public int? StoreId { get; set; }
    public string? StoreName { get; set; }
    public string? StoreAddress { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TipAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? CashierName { get; set; }
    public string? Notes { get; set; }
    public string? ImagePath { get; set; }
    public string? ImageUrl { get; set; }
    public ReceiptStatus ReceiptStatus { get; set; }
    public bool IsReturn { get; set; }
    public int? OriginalReceiptId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<ReceiptItemDTO> Items { get; set; } = new();
    public List<TagDTO> Tags { get; set; } = new();
}

public class ShareReceiptDTO
{
    [Required]
    public int UserId { get; set; }
    
    [Required]
    [StringLength(50)]
    public string RelationshipType { get; set; } = string.Empty;
    
    public int? AssignedBy { get; set; }
    
    [StringLength(500)]
    public string? Notes { get; set; }
    
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public class ReceiptStatisticsDTO
{
    public int TotalReceipts { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal AverageReceiptAmount { get; set; }
    public DateTime? FirstReceiptDate { get; set; }
    public DateTime? LastReceiptDate { get; set; }
    public int UniqueStores { get; set; }
    public decimal TotalTax { get; set; }
    public decimal TotalDiscounts { get; set; }
    public decimal TotalTips { get; set; }
}

// Receipt Item DTOs
public class ReceiptItemDTO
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
    public DateTime CreatedAt { get; set; }
}

public class CreateReceiptItemDTO
{
    public int? ProductId { get; set; }
    
    [Required]
    [StringLength(255)]
    public string ItemName { get; set; } = string.Empty;
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal Quantity { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal TotalPrice { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal DiscountAmount { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal TaxAmount { get; set; }
    
    [Range(0, 1)]
    public decimal TaxRate { get; set; }
    
    [StringLength(500)]
    public string? ItemNotes { get; set; }
    
    public int? LineNumber { get; set; }
    public bool IsReturnItem { get; set; }
}