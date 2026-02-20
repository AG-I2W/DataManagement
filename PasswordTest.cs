using System;
using System.Security.Cryptography;
using System.Text;

public class PasswordTest
{
    public static void Main(string[] args)
    {
        string password = "Test123!";
        string salt = "salt123";
        
        string hashedPassword = HashPassword(password, salt);
        Console.WriteLine($"Input: {password} + {salt}");
        Console.WriteLine($"Hash: {hashedPassword}");
        
        // Expected hash from database
        string expectedHash = "wvcZnkXiYpuvzmZbAdMmnfHaaMHRPRM6oB1y6UpqCV4=";
        Console.WriteLine($"Expected: {expectedHash}");
        Console.WriteLine($"Match: {hashedPassword == expectedHash}");
    }
    
    private static string HashPassword(string password, string salt)
    {
        using (var sha256 = SHA256.Create())
        {
            var saltedPassword = password + salt;
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}