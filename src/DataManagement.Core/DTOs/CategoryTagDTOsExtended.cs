using System.ComponentModel.DataAnnotations;

namespace DataManagement.Core.DTOs;

// Category DTOs
public class CategoryDTO
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentCategoryId { get; set; }
    public string? ParentCategoryName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ProductCount { get; set; }
    public int SubcategoryCount { get; set; }
}

public class CreateCategoryDTO
{
    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    public int? ParentCategoryId { get; set; }
}

public class UpdateCategoryDTO
{
    [StringLength(100)]
    public string? CategoryName { get; set; }
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    public int? ParentCategoryId { get; set; }
}

public class CategoryDetailDTO
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentCategoryId { get; set; }
    public string? ParentCategoryName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ProductCount { get; set; }
    public int SubcategoryCount { get; set; }
    public List<CategoryDTO> Subcategories { get; set; } = new();
    public List<ProductDTO> Products { get; set; } = new();
    public List<CategoryPathDTO> CategoryPath { get; set; } = new();
}

public class CategoryTreeDTO
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentCategoryId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ProductCount { get; set; }
    public List<CategoryTreeDTO> Children { get; set; } = new();
}

public class CategoryPathDTO
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int Level { get; set; }
}

public class MoveCategoryDTO
{
    public int? NewParentCategoryId { get; set; }
}

public class AssignProductsToCategoryDTO
{
    [Required]
    public List<int> ProductIds { get; set; } = new();
}

public class RemoveProductsFromCategoryDTO
{
    [Required]
    public List<int> ProductIds { get; set; } = new();
}

public class CategoryStatisticsDTO
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public int SubcategoryCount { get; set; }
    public decimal TotalSpent { get; set; }
    public int TotalPurchases { get; set; }
    public decimal AverageItemPrice { get; set; }
    public DateTime? FirstPurchaseDate { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
}

public class CategorySpendingDTO
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int ReceiptCount { get; set; }
    public decimal AverageSpent { get; set; }
    public decimal Percentage { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
}

// Tag DTOs
public class TagDTO
{
    public int TagId { get; set; }
    public string TagName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? CreatedBy { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int UsageCount { get; set; }
}

public class CreateTagDTO
{
    [Required]
    [StringLength(50)]
    public string TagName { get; set; } = string.Empty;
    
    [StringLength(7)]
    public string? Color { get; set; }
    
    [StringLength(255)]
    public string? Description { get; set; }
    
    public int? CreatedBy { get; set; }
}

public class UpdateTagDTO
{
    [StringLength(50)]
    public string? TagName { get; set; }
    
    [StringLength(7)]
    public string? Color { get; set; }
    
    [StringLength(255)]
    public string? Description { get; set; }
}

public class TagDetailDTO
{
    public int TagId { get; set; }
    public string TagName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? CreatedBy { get; set; }
    public string? CreatorName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int UsageCount { get; set; }
    public DateTime? LastUsed { get; set; }
    public List<ReceiptDTO> RecentReceipts { get; set; } = new();
}

public class AssignTagToReceiptDTO
{
    public int? AssignedBy { get; set; }
}

public class TagUsageDTO
{
    public int TagId { get; set; }
    public string TagName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int UsageCount { get; set; }
    public bool IsGlobal { get; set; } = false;
    public decimal TotalSpent { get; set; }
    public DateTime? LastUsed { get; set; }
}

public class TagStatisticsDTO
{
    public int TagId { get; set; }
    public string TagName { get; set; } = string.Empty;
    public int UsageCount { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal AverageReceiptAmount { get; set; }
    public int UniqueStores { get; set; }
    public DateTime? FirstUsed { get; set; }
    public DateTime? LastUsed { get; set; }
    public List<StoreSpendingDTO> TopStores { get; set; } = new();
    public List<CategorySpendingDTO> TopCategories { get; set; } = new();
}

public class BulkAssignTagsDTO
{
    [Required]
    public List<int> ReceiptIds { get; set; } = new();
    
    [Required]
    public List<int> TagIds { get; set; } = new();
    
    public int? AssignedBy { get; set; }
}

public class BulkRemoveTagsDTO
{
    [Required]
    public List<int> ReceiptIds { get; set; } = new();
    
    [Required]
    public List<int> TagIds { get; set; } = new();
}