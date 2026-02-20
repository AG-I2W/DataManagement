using Microsoft.AspNetCore.Mvc;
using DataManagement.Core.DTOs;
using DataManagement.Core.Interfaces;
using DataManagement.Core.Services;
using DataManagement.Core.Models;

namespace DataManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserRepository userRepository, IUnitOfWork unitOfWork, ILogger<AuthController> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
    {
        try
        {
            // Find user by username
            var user = await _userRepository.GetByUsernameAsync(request.Username);
            
            if (user == null || !user.IsActive)
            {
                return Ok(new AuthResultDTO
                {
                    Success = false,
                    Message = "Invalid credentials"
                });
            }

            // Verify password
            if (!PasswordHasher.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt ?? ""))
            {
                // Increment failed login attempts
                user.FailedLoginAttempts++;
                await _userRepository.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return Ok(new AuthResultDTO
                {
                    Success = false,
                    Message = "Invalid credentials"
                });
            }

            // Reset failed login attempts and update last login
            user.FailedLoginAttempts = 0;
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new AuthResultDTO
            {
                Success = true,
                Message = "Login successful",
                Token = "Bearer demo-token", // TODO: Implement JWT token generation
                User = new UserDTO
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    FullName = $"{user.FirstName?.Trim()} {user.LastName?.Trim()}".Trim(),
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed for username: {Username}. Error: {Error}", request.Username, ex.Message);
            return StatusCode(500, new AuthResultDTO
            {
                Success = false,
                Message = "An error occurred during login",
                ErrorMessage = ex.Message
            });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserDTO request)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(request.Username) || 
                string.IsNullOrWhiteSpace(request.Email) || 
                string.IsNullOrWhiteSpace(request.Password))
            {
                return Ok(new AuthResultDTO
                {
                    Success = false,
                    Message = "Username, email, and password are required"
                });
            }

            // Check if username already exists
            if (await _userRepository.UsernameExistsAsync(request.Username))
            {
                return Ok(new AuthResultDTO
                {
                    Success = false,
                    Message = "Username already exists"
                });
            }

            // Check if email already exists
            if (await _userRepository.EmailExistsAsync(request.Email))
            {
                return Ok(new AuthResultDTO
                {
                    Success = false,
                    Message = "Email already exists"
                });
            }

            // Hash the password
            var (passwordHash, passwordSalt) = PasswordHasher.HashPassword(request.Password);

            // Create new user
            var newUser = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                FirstName = request.FirstName,
                LastName = request.LastName,
                IsActive = true,
                IsEmailVerified = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Save to database
            var savedUser = await _userRepository.AddAsync(newUser);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new AuthResultDTO
            {
                Success = true,
                Message = "Registration successful",
                Token = "Bearer demo-token", // TODO: Implement JWT token generation
                User = new UserDTO
                {
                    UserId = savedUser.UserId,
                    Username = savedUser.Username,
                    Email = savedUser.Email,
                    FirstName = savedUser.FirstName,
                    LastName = savedUser.LastName,
                    FullName = $"{savedUser.FirstName?.Trim()} {savedUser.LastName?.Trim()}".Trim(),
                    IsActive = savedUser.IsActive,
                    CreatedAt = savedUser.CreatedAt,
                    UpdatedAt = savedUser.UpdatedAt
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Registration failed for username: {Username}. Error: {Error}", request.Username, ex.Message);
            return StatusCode(500, new AuthResultDTO
            {
                Success = false,
                Message = "An error occurred during registration",
                ErrorMessage = ex.Message
            });
        }
    }
}
