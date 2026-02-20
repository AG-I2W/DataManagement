using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataManagement.Desktop.Services;
using DataManagement.Core.DTOs;
using System.Collections.ObjectModel;
using System.IO;

namespace DataManagement.Desktop.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthenticationService _authService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string firstName = string.Empty;

    [ObservableProperty]
    private string lastName = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    [ObservableProperty]
    private bool isLoginMode = true;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public event EventHandler? LoginSuccessful;

    public LoginViewModel(IAuthenticationService authService, IDialogService dialogService)
    {
        _authService = authService;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please enter username and password";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            var success = await _authService.LoginAsync(Username, Password);
            if (!success)
            {
                ErrorMessage = "Invalid username or password";
            }
            else
            {
                // Login successful, trigger event to close window
                LoginSuccessful?.Invoke(this, EventArgs.Empty);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Login failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        // Debug: Check what values we have
        System.Diagnostics.Debug.WriteLine($"Register attempt - Username: '{Username}', Email: '{Email}', FirstName: '{FirstName}', LastName: '{LastName}'");
        
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Email) || 
            string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(FirstName) || 
            string.IsNullOrWhiteSpace(LastName))
        {
            ErrorMessage = "Please fill in all required fields";
            return;
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Passwords do not match";
            return;
        }

        if (Password.Length < 6)
        {
            ErrorMessage = "Password must be at least 6 characters long";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            var (success, errorMessage) = await _authService.RegisterAsync(Username, Email, Password, FirstName, LastName);
            if (success)
            {
                // Registration successful, switch to login mode
                await _dialogService.ShowInfoAsync("Success", "Registration successful! You can now login with your credentials.");
                IsLoginMode = true;
                ClearFields();
            }
            else
            {
                // Show the specific error message from the service
                ErrorMessage = GetUserFriendlyErrorMessage(errorMessage);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = GetUserFriendlyErrorMessage(ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void ToggleMode()
    {
        IsLoginMode = !IsLoginMode;
        ErrorMessage = string.Empty;
        ClearFields();
    }

    private string GetUserFriendlyErrorMessage(string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(errorMessage))
            return "Registration failed. Please try again.";
            
        // Convert common error messages to user-friendly versions
        var lowerError = errorMessage.ToLower();
        
        if (lowerError.Contains("username") && lowerError.Contains("already"))
            return "This username is already taken. Please choose a different username.";
            
        if (lowerError.Contains("email") && lowerError.Contains("already"))
            return "This email address is already registered. Please use a different email or try logging in.";
            
        if (lowerError.Contains("invalid") && lowerError.Contains("email"))
            return "Please enter a valid email address.";
            
        if (lowerError.Contains("password") && lowerError.Contains("requirement"))
            return "Password does not meet security requirements. Please use at least 6 characters.";
            
        if (lowerError.Contains("connection") || lowerError.Contains("network"))
            return "Unable to connect to the server. Please check your internet connection.";
            
        if (lowerError.Contains("timeout"))
            return "Request timed out. Please try again.";
            
        if (lowerError.Contains("server error") || lowerError.Contains("500"))
            return "Server is experiencing issues. Please try again later.";
            
        if (lowerError.Contains("bad request") || lowerError.Contains("400"))
            return "Invalid registration data. Please check your information and try again.";
            
        // If it's already a user-friendly message, return as-is
        if (errorMessage.Length < 100 && !errorMessage.Contains("Exception") && !errorMessage.Contains("at "))
            return errorMessage;
            
        // Default fallback for technical errors
        return "Registration failed due to a technical issue. Please try again or contact support if the problem persists.";
    }

    private void ClearFields()
    {
        Username = string.Empty;
        Password = string.Empty;
        Email = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
        ConfirmPassword = string.Empty;
    }
}

public partial class ReceiptsViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly IDialogService _dialogService;
    private readonly IImageService _imageService;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private ReceiptDTO? selectedReceipt;

    [ObservableProperty]
    private DateTime? searchStartDate;

    [ObservableProperty]
    private DateTime? searchEndDate;

    public ObservableCollection<ReceiptDTO> Receipts { get; } = new();

    public ReceiptsViewModel(IApiService apiService, IDialogService dialogService, IImageService imageService)
    {
        _apiService = apiService;
        _dialogService = dialogService;
        _imageService = imageService;
    }

    [RelayCommand]
    private async Task LoadReceiptsAsync()
    {
        IsLoading = true;
        try
        {
            var receipts = await _apiService.GetReceiptsAsync();
            Receipts.Clear();
            foreach (var receipt in receipts)
            {
                Receipts.Add(receipt);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Error", $"Failed to load receipts: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SearchReceiptsAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await LoadReceiptsAsync();
            return;
        }

        IsLoading = true;
        try
        {
            var receipts = await _apiService.SearchReceiptsAsync(SearchText, SearchStartDate, SearchEndDate);
            Receipts.Clear();
            foreach (var receipt in receipts)
            {
                Receipts.Add(receipt);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Error", $"Failed to search receipts: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task DeleteReceiptAsync(ReceiptDTO receipt)
    {
        if (receipt == null) return;

        var confirm = await _dialogService.ShowConfirmationAsync("Delete Receipt", 
            $"Are you sure you want to delete the receipt from {receipt.StoreName}?");
        
        if (confirm)
        {
            try
            {
                await _apiService.DeleteReceiptAsync(receipt.Id);
                Receipts.Remove(receipt);
                if (SelectedReceipt == receipt)
                {
                    SelectedReceipt = null;
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowErrorAsync("Error", $"Failed to delete receipt: {ex.Message}");
            }
        }
    }

    [RelayCommand]
    private async Task UploadImageAsync()
    {
        if (SelectedReceipt == null) return;

        var fileName = await _dialogService.ShowOpenFileDialogAsync(
            "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*");
        
        if (!string.IsNullOrEmpty(fileName))
        {
            try
            {
                var imageData = await File.ReadAllBytesAsync(fileName);
                
                if (!_imageService.IsValidImageFormat(fileName))
                {
                    await _dialogService.ShowErrorAsync("Invalid Format", "Please select a valid image file.");
                    return;
                }

                // Resize image if too large
                if (imageData.Length > 5 * 1024 * 1024) // 5MB
                {
                    imageData = await _imageService.ResizeImageAsync(imageData, 1920, 1080);
                }

                await _apiService.UploadReceiptImageAsync(SelectedReceipt.Id, imageData, Path.GetFileName(fileName));
                await _dialogService.ShowInfoAsync("Success", "Image uploaded successfully!");
            }
            catch (Exception ex)
            {
                await _dialogService.ShowErrorAsync("Error", $"Failed to upload image: {ex.Message}");
            }
        }
    }
}