namespace DataManagement.Core.Models;

public class CategoryProduct
{
    public int CategoryId { get; set; }
    public int ProductId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual Category Category { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}