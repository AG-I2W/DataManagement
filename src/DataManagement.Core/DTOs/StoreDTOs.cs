using System.ComponentModel.DataAnnotations;

namespace DataManagement.Core.DTOs;

// Store DTOs
public class StoreDto
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string? StoreAddress { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string Country { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? StoreType { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateStoreDto
{
    [Required]
    [StringLength(255)]
    public string StoreName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? StoreAddress { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? State { get; set; }

    [StringLength(20)]
    public string? ZipCode { get; set; }

    [StringLength(100)]
    public string Country { get; set; } = "USA";

    [Phone]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [EmailAddress]
    [StringLength(255)]
    public string? Email { get; set; }

    [Url]
    [StringLength(500)]
    public string? Website { get; set; }

    [StringLength(100)]
    public string? StoreType { get; set; }
}

public class UpdateStoreDto
{
    [Required]
    [StringLength(255)]
    public string StoreName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? StoreAddress { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(50)]
    public string? State { get; set; }

    [StringLength(20)]
    public string? ZipCode { get; set; }

    [StringLength(100)]
    public string Country { get; set; } = "USA";

    [Phone]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [EmailAddress]
    [StringLength(255)]
    public string? Email { get; set; }

    [Url]
    [StringLength(500)]
    public string? Website { get; set; }

    [StringLength(100)]
    public string? StoreType { get; set; }

    public bool IsActive { get; set; } = true;
}