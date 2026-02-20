using System.ComponentModel.DataAnnotations;

namespace DataManagement.Core.DTOs;

// Authentication DTOs
public class RegisterUserDTO
{
    [Required]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;
}

public class LoginRequestDTO
{
    [Required]
    public string Username { get; set; } = string.Empty; // Can be username or email

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class AuthResultDTO
{
    public bool Success { get; set; }
    public string Token { get; set; } = string.Empty;
    public UserDTO User { get; set; } = new();
    public string Message { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime? ExpiresAt { get; set; }
}