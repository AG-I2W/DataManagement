using Microsoft.EntityFrameworkCore;
using DataManagement.Core.Interfaces;
using DataManagement.Core.Models;
using DataManagement.Infrastructure.Data;

namespace DataManagement.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    private readonly DataManagementDbContext _dbContext;

    public UserRepository(DataManagementDbContext context) : base(context)
    {
        _dbContext = context;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _dbContext.Users
            .AnyAsync(u => u.Username == username);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _dbContext.Users
            .AnyAsync(u => u.Email == email);
    }

    public async Task UpdateLastLoginAsync(int userId)
    {
        var user = await GetByIdAsync(userId);
        if (user != null)
        {
            user.LastLoginAt = DateTime.UtcNow;
            Update(user);
        }
    }
}