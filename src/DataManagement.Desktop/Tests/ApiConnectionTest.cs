using System;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using DataManagement.Core.DTOs;

namespace DataManagement.Desktop.Tests;

public class ApiConnectionTest
{
    public static async Task TestApiConnection()
    {
        Console.WriteLine("🔍 Testing Desktop App API Connection...");
        
        using var httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri("http://localhost:5094");
        
        try
        {
            // Test health endpoint
            var healthResponse = await httpClient.GetAsync("api/health");
            Console.WriteLine($"Health Check: {healthResponse.StatusCode}");
            if (healthResponse.IsSuccessStatusCode)
            {
                var healthContent = await healthResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"Health Response: {healthContent}");
            }
            
            // Test login
            var loginDto = new LoginRequestDTO { Username = "anshul2", Password = "anshul1" };
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var json = JsonSerializer.Serialize(loginDto, jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            Console.WriteLine($"Sending login request: {json}");
            var loginResponse = await httpClient.PostAsync("api/auth/login", content);
            Console.WriteLine($"Login Status: {loginResponse.StatusCode}");
            
            if (loginResponse.IsSuccessStatusCode)
            {
                var responseContent = await loginResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"Login Response: {responseContent}");
                
                var result = JsonSerializer.Deserialize<AuthResultDTO>(responseContent, jsonOptions);
                Console.WriteLine($"Parsed - Success: {result?.Success}, Token: '{result?.Token}'");
            }
            else
            {
                var errorContent = await loginResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"Login Error: {errorContent}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Exception: {ex.Message}");
        }
        
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}