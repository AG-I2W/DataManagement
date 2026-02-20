namespace DataManagement.Core.Models;

public class Tag
{
    public int TagId { get; set; }
    public string TagName { get; set; } = string.Empty;
    public string Color { get; set; } = "#808080";
    public string? Description { get; set; }
    public string? IconName { get; set; }
    public string TagType { get; set; } = "CUSTOM";
    public bool IsGlobal { get; set; } = false;
    public int? CreatedBy { get; set; }
    public int UsageCount { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual User? CreatedByUser { get; set; }
    public virtual ICollection<ReceiptTag> ReceiptTags { get; set; } = new List<ReceiptTag>();
}