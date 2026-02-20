namespace DataManagement.Core.Models;

public class UserReceipt
{
    public int UserId { get; set; }
    public int ReceiptId { get; set; }
    public string RelationshipType { get; set; } = "OWNER";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? AssignedBy { get; set; }
    public string? Notes { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = false;

    // Navigation Properties
    public virtual User User { get; set; } = null!;
    public virtual Receipt Receipt { get; set; } = null!;
    public virtual User? AssignedByUser { get; set; }
}