namespace DataManagement.Core.Models;

public class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public int? CategoryId { get; set; }
    public string? Barcode { get; set; }
    public string? UpcCode { get; set; }
    public string? Description { get; set; }
    public decimal? AveragePrice { get; set; }
    public string UnitType { get; set; } = "Each";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual Category? Category { get; set; }
    public virtual ICollection<ReceiptItem> ReceiptItems { get; set; } = new List<ReceiptItem>();
    public virtual ICollection<CategoryProduct> CategoryProducts { get; set; } = new List<CategoryProduct>();
}