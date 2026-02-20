using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataManagement.Desktop.Services;
using DataManagement.Core.DTOs;
using System.Collections.ObjectModel;

namespace DataManagement.Desktop.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IAuthenticationService _authService;
    private readonly INavigationService _navigationService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private string currentViewName = "Dashboard";

    [ObservableProperty]
    private string currentViewSubtitle = "Manage your data efficiently with modern tools";

    [ObservableProperty]
    private bool isAuthenticated;

    [ObservableProperty]
    private UserDTO? currentUser;

    [ObservableProperty]
    private string statusMessage = "Ready";

    [ObservableProperty]
    private bool isLoading;

    public ObservableCollection<NavigationItem> NavigationItems { get; } = new();

    public MainViewModel(
        IAuthenticationService authService,
        INavigationService navigationService,
        IDialogService dialogService)
    {
        _authService = authService;
        _navigationService = navigationService;
        _dialogService = dialogService;

        _authService.AuthenticationChanged += OnAuthenticationChanged;
        _navigationService.Navigated += OnNavigated;

        InitializeNavigationItems();
        IsAuthenticated = _authService.IsAuthenticated;
        CurrentUser = _authService.CurrentUser;
    }

    private void InitializeNavigationItems()
    {
        NavigationItems.Add(new NavigationItem { Name = "Dashboard", Icon = "📊", ViewName = "Dashboard" });
        NavigationItems.Add(new NavigationItem { Name = "Receipts", Icon = "🧾", ViewName = "Receipts" });
        NavigationItems.Add(new NavigationItem { Name = "Stores", Icon = "🏪", ViewName = "Stores" });
        NavigationItems.Add(new NavigationItem { Name = "Products", Icon = "📦", ViewName = "Products" });
        NavigationItems.Add(new NavigationItem { Name = "Categories", Icon = "📂", ViewName = "Categories" });
        NavigationItems.Add(new NavigationItem { Name = "Tags", Icon = "🏷️", ViewName = "Tags" });
        NavigationItems.Add(new NavigationItem { Name = "Analytics", Icon = "📈", ViewName = "Analytics" });
        NavigationItems.Add(new NavigationItem { Name = "Profile", Icon = "👤", ViewName = "UserProfile" });
        NavigationItems.Add(new NavigationItem { Name = "Settings", Icon = "⚙️", ViewName = "Settings" });
    }

    [RelayCommand]
    private void NavigateToView(string viewName)
    {
        if (!string.IsNullOrEmpty(viewName))
        {
            _navigationService.NavigateTo(viewName);
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        var confirm = await _dialogService.ShowConfirmationAsync("Logout", "Are you sure you want to logout?");
        if (confirm)
        {
            IsLoading = true;
            StatusMessage = "Logging out...";
            
            try
            {
                await _authService.LogoutAsync();
                StatusMessage = "Logged out successfully";
            }
            catch (Exception ex)
            {
                await _dialogService.ShowErrorAsync("Logout Error", $"Failed to logout: {ex.Message}");
                StatusMessage = "Logout failed";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

    [RelayCommand]
    private void ShowAbout()
    {
        _dialogService.ShowInfoAsync("About", "DataManagement Desktop Application\nVersion 1.0.0\n\nA comprehensive receipt and expense management solution.");
    }

    private void OnAuthenticationChanged(object? sender, AuthenticationChangedEventArgs e)
    {
        IsAuthenticated = e.IsAuthenticated;
        CurrentUser = e.User;

        if (IsAuthenticated)
        {
            StatusMessage = $"Welcome, {CurrentUser?.FirstName}!";
            CurrentViewName = "Dashboard";
            CurrentViewSubtitle = "Manage your data efficiently with modern tools";
        }
        else
        {
            StatusMessage = "Please login to continue";
            CurrentViewName = "Login";
            CurrentViewSubtitle = "Sign in to access your account";
        }
    }

    private void OnNavigated(object? sender, NavigationEventArgs e)
    {
        CurrentViewName = e.ViewName;
        CurrentViewSubtitle = e.ViewSubtitle;
        StatusMessage = $"Navigated to {e.ViewName}";
    }
}

public class NavigationItem
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string ViewName { get; set; } = string.Empty;
    public string? ViewSubtitle { get; set; } = string.Empty;
}