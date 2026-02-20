using System.Security.Cryptography;
using System.Text;

namespace DataManagement.Core.Services;

public static class PasswordHasher
{
    /// <summary>
    /// Creates a password hash using PBKDF2 with a random salt
    /// </summary>
    /// <param name="password">The password to hash</param>
    /// <returns>A tuple containing the hash and salt</returns>
    public static (string Hash, string Salt) HashPassword(string password)
    {
        // Generate a random salt
        byte[] saltBytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(saltBytes);
        }
        
        string salt = Convert.ToBase64String(saltBytes);
        string hash = HashPasswordWithSalt(password, salt);
        
        return (hash, salt);
    }
    
    /// <summary>
    /// Verifies a password against a stored hash and salt
    /// </summary>
    /// <param name="password">The password to verify</param>
    /// <param name="hash">The stored hash</param>
    /// <param name="salt">The stored salt</param>
    /// <returns>True if the password matches</returns>
    public static bool VerifyPassword(string password, string hash, string salt)
    {
        try
        {
            // Check for null or empty values
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash) || string.IsNullOrEmpty(salt))
            {
                return false;
            }

            string computedHash = HashPasswordWithSalt(password, salt);
            return computedHash == hash;
        }
        catch (FormatException)
        {
            // Invalid Base64 salt - password verification fails
            return false;
        }
        catch (Exception)
        {
            // Any other error - password verification fails
            return false;
        }
    }
    
    /// <summary>
    /// Creates a hash from a password and salt using PBKDF2
    /// </summary>
    /// <param name="password">The password to hash</param>
    /// <param name="salt">The salt to use</param>
    /// <returns>The resulting hash</returns>
    private static string HashPasswordWithSalt(string password, string salt)
    {
        byte[] saltBytes = Convert.FromBase64String(salt);
        
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256))
        {
            byte[] hashBytes = pbkdf2.GetBytes(32);
            return Convert.ToBase64String(hashBytes);
        }
    }
}