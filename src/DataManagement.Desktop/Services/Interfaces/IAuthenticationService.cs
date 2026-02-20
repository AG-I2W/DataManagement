using DataManagement.Core.DTOs;

namespace DataManagement.Desktop.Services;

public interface IAuthenticationService
{
    bool IsAuthenticated { get; }
    UserDTO? CurrentUser { get; }
    string? Token { get; }
    event EventHandler<AuthenticationChangedEventArgs>? AuthenticationChanged;

    Task<bool> LoginAsync(string username, string password);
    Task<(bool Success, string ErrorMessage)> RegisterAsync(string username, string email, string password, string firstName, string lastName);
    Task LogoutAsync();
    Task<bool> RefreshTokenAsync();
    void SetAuthenticationInfo(string token, UserDTO user);
}

public class AuthenticationChangedEventArgs : EventArgs
{
    public bool IsAuthenticated { get; set; }
    public UserDTO? User { get; set; }
}