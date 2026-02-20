namespace DataManagement.Core.Models;

public class ReceiptTag
{
    public int ReceiptId { get; set; }
    public int TagId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public int? AssignedBy { get; set; }

    // Navigation Properties
    public virtual Receipt Receipt { get; set; } = null!;
    public virtual Tag Tag { get; set; } = null!;
    public virtual User? AssignedByUser { get; set; }
}