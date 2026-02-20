using DataManagement.Core.Models;
using DataManagement.Core.DTOs;

namespace DataManagement.Core.Interfaces;

// Service Interfaces
public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    Task<UserDto> RegisterAsync(CreateUserDto createUserDto);
    Task<string> GenerateJwtTokenAsync(User user);
    Task<bool> ValidateTokenAsync(string token);
    Task<User?> GetUserFromTokenAsync(string token);
}

public interface IUserService
{
    Task<UserDto?> GetUserByIdAsync(int userId);
    Task<UserDto?> GetUserByUsernameAsync(string username);
    Task<UserDto> CreateUserAsync(CreateUserDto createUserDto);
    Task<UserDto?> UpdateUserAsync(int userId, UserDto userDto);
    Task<bool> DeleteUserAsync(int userId);
    Task<PagedResultDto<UserDto>> GetUsersAsync(int page, int pageSize);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
}