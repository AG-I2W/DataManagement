using System.Windows;
using DataManagement.Desktop.Services;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.DependencyInjection;

namespace DataManagement.Desktop.Views
{
    public partial class ApiTestWindow : Window
    {
        private readonly IApiService? _apiService;

        public ApiTestWindow()
        {
            InitializeComponent();
            var app = (App)Application.Current;
            // Temporarily disable DI dependency to fix build
            _apiService = null; // app.Host?.Services?.GetService<IApiService>();
        }

        private async void TestConnection_Click(object sender, RoutedEventArgs e)
        {
            AddResult("=== Testing API Connection ===");
            
            if (_apiService == null)
            {
                AddResult("ERROR: ApiService is null!");
                return;
            }

            try
            {
                AddResult("Attempting to connect to API...");
                var isConnected = await _apiService.TestConnectionAsync();
                AddResult($"Connection test result: {(isConnected ? "SUCCESS" : "FAILED")}");
            }
            catch (Exception ex)
            {
                AddResult($"Connection test exception: {ex.Message}");
                AddResult($"Stack trace: {ex.StackTrace}");
            }
        }

        private async void TestRegistration_Click(object sender, RoutedEventArgs e)
        {
            AddResult("\n=== Testing User Registration ===");
            
            if (_apiService == null)
            {
                AddResult("ERROR: ApiService is null!");
                return;
            }

            try
            {
                var testUser = new RegisterUserDTO
                {
                    Username = $"testuser_{DateTime.Now:yyyyMMddHHmmss}",
                    Email = $"test_{DateTime.Now:yyyyMMddHHmmss}@example.com",
                    Password = "password123",
                    FirstName = "Test",
                    LastName = "User"
                };

                AddResult($"Attempting to register user: {testUser.Username}");
                AddResult($"Email: {testUser.Email}");
                
                var result = await _apiService.RegisterAsync(testUser);
                
                AddResult($"Registration result:");
                AddResult($"  Success: {result.Success}");
                AddResult($"  Token: {(string.IsNullOrEmpty(result.Token) ? "null/empty" : "received")}");
                AddResult($"  Error: {result.ErrorMessage ?? "none"}");
                
                if (result.User != null)
                {
                    AddResult($"  User ID: {result.User.UserId}");
                    AddResult($"  Username: {result.User.Username}");
                }
            }
            catch (Exception ex)
            {
                AddResult($"Registration test exception: {ex.Message}");
                if (ex.InnerException != null)
                {
                    AddResult($"Inner exception: {ex.InnerException.Message}");
                }
                AddResult($"Stack trace: {ex.StackTrace}");
            }
        }

        private void AddResult(string message)
        {
            Dispatcher.Invoke(() =>
            {
                ResultsTextBlock.Text += $"{DateTime.Now:HH:mm:ss} - {message}\n";
            });
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}