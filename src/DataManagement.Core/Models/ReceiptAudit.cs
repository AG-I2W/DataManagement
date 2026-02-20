namespace DataManagement.Core.Models;

public class ReceiptAudit
{
    public int AuditId { get; set; }
    public int ReceiptId { get; set; }
    public int UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public virtual Receipt Receipt { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}