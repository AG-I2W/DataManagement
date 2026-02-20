using DataManagement.Core.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;

namespace DataManagement.Desktop.Services.Implementations;

public class AuthenticationService : IAuthenticationService
{
    private readonly IApiService _apiService;
    private UserDTO? _currentUser;
    private string? _token;

    public bool IsAuthenticated => !string.IsNullOrEmpty(_token) && _currentUser != null;
    public UserDTO? CurrentUser => _currentUser;
    public string? Token => _token;

    public event EventHandler<AuthenticationChangedEventArgs>? AuthenticationChanged;

    public AuthenticationService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"AuthService.LoginAsync called with: username='{username}'");
            
            var loginDto = new LoginRequestDTO { Username = username, Password = password };
            var result = await _apiService.LoginAsync(loginDto);

            System.Diagnostics.Debug.WriteLine($"API LoginAsync result: Success={result.Success}, Token='{result.Token}', Message='{result.Message}'");
            
            if (result.Success && !string.IsNullOrEmpty(result.Token))
            {
                System.Diagnostics.Debug.WriteLine("Setting authentication info - login successful");
                SetAuthenticationInfo(result.Token, result.User);
                return true;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"Login failed - Success: {result.Success}, Token empty: {string.IsNullOrEmpty(result.Token)}");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoginAsync exception: {ex.Message}");
        }

        return false;
    }

    public async Task<(bool Success, string ErrorMessage)> RegisterAsync(string username, string email, string password, string firstName, string lastName)
    {
        try
        {
            // Debug logging
            System.Diagnostics.Debug.WriteLine($"AuthService.RegisterAsync called with: username='{username}', email='{email}', firstName='{firstName}', lastName='{lastName}'");
            
            var registerDto = new RegisterUserDTO
            {
                Username = username,
                Email = email,
                Password = password,
                FirstName = firstName,
                LastName = lastName
            };

            var result = await _apiService.RegisterAsync(registerDto);
            System.Diagnostics.Debug.WriteLine($"API RegisterAsync result: Success={result.Success}, ErrorMessage='{result.ErrorMessage}'");
            
            if (result.Success && !string.IsNullOrEmpty(result.Token))
            {
                SetAuthenticationInfo(result.Token, result.User);
                return (true, string.Empty);
            }
            
            // Return the specific error message from the API
            return (false, result.ErrorMessage ?? "Registration failed. Please check your information and try again.");
        }
        catch (HttpRequestException httpEx)
        {
            System.Diagnostics.Debug.WriteLine($"RegisterAsync HTTP exception: {httpEx.Message}");
            return (false, "Unable to connect to the server. Please check your internet connection and try again.");
        }
        catch (TaskCanceledException timeoutEx)
        {
            System.Diagnostics.Debug.WriteLine($"RegisterAsync timeout: {timeoutEx.Message}");
            return (false, "Request timed out. Please try again.");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"RegisterAsync exception: {ex.Message}");
            return (false, $"An unexpected error occurred: {ex.Message}");
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            await _apiService.LogoutAsync();
        }
        catch (Exception)
        {
            // Log error
        }
        finally
        {
            _token = null;
            _currentUser = null;
            AuthenticationChanged?.Invoke(this, new AuthenticationChangedEventArgs
            {
                IsAuthenticated = false,
                User = null
            });
        }
    }

    public async Task<bool> RefreshTokenAsync()
    {
        if (string.IsNullOrEmpty(_token))
            return false;

        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadJwtToken(_token);
            
            // Check if token expires in next 5 minutes
            if (jsonToken.ValidTo <= DateTime.UtcNow.AddMinutes(5))
            {
                // Token is expiring soon, try to refresh
                var currentUser = await _apiService.GetCurrentUserAsync();
                if (currentUser != null)
                {
                    // Keep the same UserDTO type
                    _currentUser = currentUser;
                    return true;
                }
                else
                {
                    await LogoutAsync();
                    return false;
                }
            }

            return true;
        }
        catch (Exception)
        {
            await LogoutAsync();
            return false;
        }
    }

    public void SetAuthenticationInfo(string token, UserDTO user)
    {
        _token = token;
        _currentUser = user;
        
        AuthenticationChanged?.Invoke(this, new AuthenticationChangedEventArgs
        {
            IsAuthenticated = true,
            User = user
        });
    }
}