using System.ComponentModel.DataAnnotations;

namespace DataManagement.Core.Models;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PasswordSalt { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsEmailVerified { get; set; } = false;
    public bool IsPhoneVerified { get; set; } = false;
    public int FailedLoginAttempts { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public DateTime? LastPasswordChange { get; set; }

    // Navigation Properties
    public virtual ICollection<UserReceipt> UserReceipts { get; set; } = new List<UserReceipt>();
    public virtual ICollection<Tag> CreatedTags { get; set; } = new List<Tag>();
    public virtual ICollection<UserAudit> UserAudits { get; set; } = new List<UserAudit>();
    
    // Computed Properties
    public string FullName => $"{FirstName} {LastName}".Trim();
}