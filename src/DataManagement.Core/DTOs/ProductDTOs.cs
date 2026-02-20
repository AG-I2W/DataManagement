using System.ComponentModel.DataAnnotations;

namespace DataManagement.Core.DTOs;

// Product DTOs
public class ProductDto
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
    public string UnitType { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateProductDto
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

    [Range(0.01, double.MaxValue)]
    public decimal? AveragePrice { get; set; }

    [Required]
    [StringLength(50)]
    public string UnitType { get; set; } = "Each";
}

public class UpdateProductDto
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

    [Range(0.01, double.MaxValue)]
    public decimal? AveragePrice { get; set; }

    [Required]
    [StringLength(50)]
    public string UnitType { get; set; } = "Each";

    public bool IsActive { get; set; } = true;
}