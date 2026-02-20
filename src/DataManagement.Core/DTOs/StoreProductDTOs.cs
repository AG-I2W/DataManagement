using System.ComponentModel.DataAnnotations;
using DataManagement.Core.Enums;

namespace DataManagement.Core.DTOs;

// Store DTOs
public class StoreDTO
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string? StoreAddress { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string Country { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? StoreType { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateStoreDTO
{
    [Required]
    [StringLength(255)]
    public string StoreName { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? StoreAddress { get; set; }
    
    [StringLength(100)]
    public string? City { get; set; }
    
    [StringLength(100)]
    public string? State { get; set; }
    
    [StringLength(20)]
    public string? ZipCode { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Country { get; set; } = string.Empty;
    
    [Phone]
    public string? PhoneNumber { get; set; }
    
    [EmailAddress]
    public string? Email { get; set; }
    
    [Url]
    public string? Website { get; set; }
    
    [StringLength(100)]
    public string? StoreType { get; set; }
}

public class UpdateStoreDTO
{
    [StringLength(255)]
    public string? StoreName { get; set; }
    
    [StringLength(500)]
    public string? StoreAddress { get; set; }
    
    [StringLength(100)]
    public string? City { get; set; }
    
    [StringLength(100)]
    public string? State { get; set; }
    
    [StringLength(20)]
    public string? ZipCode { get; set; }
    
    [StringLength(100)]
    public string? Country { get; set; }
    
    [Phone]
    public string? PhoneNumber { get; set; }
    
    [EmailAddress]
    public string? Email { get; set; }
    
    [Url]
    public string? Website { get; set; }
    
    [StringLength(100)]
    public string? StoreType { get; set; }
}

public class StoreDetailDTO
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string? StoreAddress { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string Country { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? StoreType { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int TotalReceipts { get; set; }
    public decimal TotalSpent { get; set; }
    public DateTime? LastVisit { get; set; }
    public List<ReceiptDTO> RecentReceipts { get; set; } = new();
}

public class StoreStatisticsDTO
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public int TotalReceipts { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal AverageReceiptAmount { get; set; }
    public DateTime? FirstVisit { get; set; }
    public DateTime? LastVisit { get; set; }
    public int TotalItems { get; set; }
    public decimal TotalTax { get; set; }
    public decimal TotalDiscounts { get; set; }
    public decimal TotalTips { get; set; }
}

// Product DTOs
public class ProductDTO
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? Barcode { get; set; }
    public string? UpcCode { get; set; }
    public string? Description { get; set; }
    public decimal? AveragePrice { get; set; }
    public UnitType UnitType { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateProductDTO
{
    [Required]
    [StringLength(255)]
    public string ProductName { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string? Brand { get; set; }
    
    public int? CategoryId { get; set; }
    
    [StringLength(100)]
    public string? Barcode { get; set; }
    
    [StringLength(100)]
    public string? UpcCode { get; set; }
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? AveragePrice { get; set; }
    
    [Required]
    public UnitType UnitType { get; set; }
}

public class UpdateProductDTO
{
    [StringLength(255)]
    public string? ProductName { get; set; }
    
    [StringLength(100)]
    public string? Brand { get; set; }
    
    public int? CategoryId { get; set; }
    
    [StringLength(100)]
    public string? Barcode { get; set; }
    
    [StringLength(100)]
    public string? UpcCode { get; set; }
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? AveragePrice { get; set; }
    
    public UnitType? UnitType { get; set; }
}

public class ProductDetailDTO
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? Barcode { get; set; }
    public string? UpcCode { get; set; }
    public string? Description { get; set; }
    public decimal? AveragePrice { get; set; }
    public UnitType UnitType { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int TotalPurchases { get; set; }
    public decimal TotalQuantityPurchased { get; set; }
    public decimal LowestPrice { get; set; }
    public decimal HighestPrice { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
    public List<ProductPurchaseHistoryDTO> RecentPurchases { get; set; } = new();
    public List<ProductPriceHistoryDTO> PriceHistory { get; set; } = new();
}

public class ProductPurchaseHistoryDTO
{
    public int ReceiptId { get; set; }
    public string? StoreName { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

public class ProductPriceHistoryDTO
{
    public DateTime Date { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal MinPrice { get; set; }
    public decimal MaxPrice { get; set; }
    public int PurchaseCount { get; set; }
}

public class ProductSpendingDTO
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? CategoryName { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal TotalQuantity { get; set; }
    public decimal AveragePrice { get; set; }
    public int PurchaseCount { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
}

public class ProductQuantityDTO
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? CategoryName { get; set; }
    public decimal TotalQuantity { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal AverageUnitPrice { get; set; }
    public int PurchaseCount { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
}