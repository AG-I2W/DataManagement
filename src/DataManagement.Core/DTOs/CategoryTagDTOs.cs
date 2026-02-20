using System.ComponentModel.DataAnnotations;

namespace DataManagement.Core.DTOs;

// Category DTOs
public class CategoryDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentCategoryId { get; set; }
    public string? ParentCategoryName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<CategoryDto> SubCategories { get; set; } = new();
}

public class CreateCategoryDto
{
    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public int? ParentCategoryId { get; set; }
}

// Tag DTOs
public class TagDto
{
    public int TagId { get; set; }
    public string TagName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TagType { get; set; } = "CUSTOM";
    public bool IsGlobal { get; set; } = false;
    public int? CreatedBy { get; set; }
    public int? CreatedById { get; set; }
    public string? CreatedByUsername { get; set; }
    public string? CreatedByName { get; set; }
    public int UsageCount { get; set; } = 0;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateTagDto
{
    [Required]
    [StringLength(50)]
    public string TagName { get; set; } = string.Empty;

    [StringLength(7)]
    public string Color { get; set; } = "#808080";

    [StringLength(255)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string? TagType { get; set; } = "CUSTOM";

    public bool IsGlobal { get; set; } = false;

    public int? CreatedBy { get; set; }
}

public class UpdateCategoryDto
{
    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }

    public int? ParentCategoryId { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateTagDto
{
    [Required]
    [StringLength(50)]
    public string TagName { get; set; } = string.Empty;

    [StringLength(7)]
    public string Color { get; set; } = "#808080";

    [StringLength(255)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string? TagType { get; set; }

    public bool IsGlobal { get; set; } = false;

    public bool IsActive { get; set; } = true;
}

public class CategoryHierarchyDTO
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentCategoryId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Level { get; set; }
    public List<CategoryHierarchyDTO> SubCategories { get; set; } = new List<CategoryHierarchyDTO>();
    public int ProductCount { get; set; }
}

