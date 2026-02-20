using System;
using System.Security.Cryptography;
using System.Text;

string password = "Test123!";
string salt = "salt123";

string hashedPassword = HashPassword(password, salt);
Console.WriteLine($"Password: {password}");
Console.WriteLine($"Salt: {salt}");
Console.WriteLine($"Hash: {hashedPassword}");
Console.WriteLine();

// Check what the original database hash corresponds to
string dbHash = "wvcZnkXiYpuvzmZbAdMmnfHaaMHRPRM6oB1y6UpqCV4=";
Console.WriteLine($"Database hash: {dbHash}");

// Test different possible inputs
string[] testPasswords = { "Test123", "test123!", "Test123!", "uitest2024", "123456" };
foreach (var testPwd in testPasswords)
{
    string testHash = HashPassword(testPwd, salt);
    bool matches = testHash == dbHash;
    Console.WriteLine($"Testing '{testPwd}': {testHash} -> {(matches ? "MATCH!" : "No match")}");
}

string HashPassword(string password, string salt)
{
    using (var sha256 = SHA256.Create())
    {
        var saltedPassword = password + salt;
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
        return Convert.ToBase64String(hashedBytes);
    }
}
