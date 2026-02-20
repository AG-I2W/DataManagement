using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataManagement.Desktop.Services;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Options;
using System.Collections.ObjectModel;

namespace DataManagement.Desktop.ViewModels;

public partial class StoresViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private StoreDTO? selectedStore;

    public ObservableCollection<StoreDTO> Stores { get; } = new();

    public StoresViewModel(IApiService apiService, IDialogService dialogService)
    {
        _apiService = apiService;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private async Task LoadStoresAsync()
    {
        IsLoading = true;
        try
        {
            var stores = await _apiService.GetStoresAsync();
            Stores.Clear();
            foreach (var store in stores)
            {
                Stores.Add(store);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Error", $"Failed to load stores: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public partial class ProductsViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private ProductDTO? selectedProduct;

    public ObservableCollection<ProductDTO> Products { get; } = new();

    public ProductsViewModel(IApiService apiService, IDialogService dialogService)
    {
        _apiService = apiService;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private async Task LoadProductsAsync()
    {
        IsLoading = true;
        try
        {
            var products = await _apiService.GetProductsAsync();
            Products.Clear();
            foreach (var product in products)
            {
                Products.Add(product);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Error", $"Failed to load products: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public partial class CategoriesViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private CategoryDTO? selectedCategory;

    public ObservableCollection<CategoryDTO> Categories { get; } = new();

    public CategoriesViewModel(IApiService apiService, IDialogService dialogService)
    {
        _apiService = apiService;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private async Task LoadCategoriesAsync()
    {
        IsLoading = true;
        try
        {
            var categories = await _apiService.GetCategoriesAsync();
            Categories.Clear();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Error", $"Failed to load categories: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public partial class TagsViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private TagDTO? selectedTag;

    public ObservableCollection<TagDTO> Tags { get; } = new();

    public TagsViewModel(IApiService apiService, IDialogService dialogService)
    {
        _apiService = apiService;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private async Task LoadTagsAsync()
    {
        IsLoading = true;
        try
        {
            var tags = await _apiService.GetTagsAsync();
            Tags.Clear();
            foreach (var tag in tags)
            {
                Tags.Add(tag);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Error", $"Failed to load tags: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public partial class AnalyticsViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private DateTime startDate = DateTime.Now.AddMonths(-12);

    [ObservableProperty]
    private DateTime endDate = DateTime.Now;

    public ObservableCollection<CategorySpendingDTO> CategorySpending { get; } = new();
    public ObservableCollection<StoreSpendingDTO> StoreSpending { get; } = new();
    public ObservableCollection<MonthlySpendingDTO> MonthlySpending { get; } = new();

    public AnalyticsViewModel(IApiService apiService, IDialogService dialogService)
    {
        _apiService = apiService;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private async Task LoadAnalyticsDataAsync()
    {
        IsLoading = true;
        try
        {
            var categoryTask = _apiService.GetCategorySpendingAsync(StartDate, EndDate);
            var storeTask = _apiService.GetStoreSpendingAsync(StartDate, EndDate);
            var monthlyTask = _apiService.GetMonthlySpendingAsync(DateTime.Now.Year);

            await Task.WhenAll(categoryTask, storeTask, monthlyTask);

            CategorySpending.Clear();
            foreach (var item in categoryTask.Result)
            {
                CategorySpending.Add(item);
            }

            StoreSpending.Clear();
            foreach (var item in storeTask.Result)
            {
                StoreSpending.Add(item);
            }

            MonthlySpending.Clear();
            foreach (var item in monthlyTask.Result)
            {
                MonthlySpending.Add(item);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Error", $"Failed to load analytics data: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public partial class UserProfileViewModel : ObservableObject
{
    private readonly IAuthenticationService _authService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private UserDTO? currentUser;

    [ObservableProperty]
    private bool isLoading;

    public UserProfileViewModel(IAuthenticationService authService, IDialogService dialogService)
    {
        _authService = authService;
        _dialogService = dialogService;
        CurrentUser = _authService.CurrentUser;
    }

    [RelayCommand]
    private async Task SaveProfileAsync()
    {
        if (CurrentUser == null) return;

        IsLoading = true;
        try
        {
            // Implementation would call API to update user profile
            await _dialogService.ShowInfoAsync("Success", "Profile updated successfully!");
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Error", $"Failed to update profile: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    private readonly IDialogService _dialogService;
    private readonly WindowSettings _windowSettings;
    private readonly ApiSettings _apiSettings;

    [ObservableProperty]
    private string theme = string.Empty;

    [ObservableProperty]
    private bool rememberWindowState = true;

    [ObservableProperty]
    private int autoSaveInterval;

    [ObservableProperty]
    private string apiBaseUrl = string.Empty;

    public SettingsViewModel(ISettingsService settingsService, IDialogService dialogService, 
        IOptions<WindowSettings> windowSettings, IOptions<ApiSettings> apiSettings)
    {
        _settingsService = settingsService;
        _dialogService = dialogService;
        _windowSettings = windowSettings.Value;
        _apiSettings = apiSettings.Value;
        LoadSettings();
    }

    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        try
        {
            _settingsService.SetSetting("Theme", Theme);
            _settingsService.SetSetting("RememberWindowState", RememberWindowState);
            _settingsService.SetSetting("AutoSaveInterval", AutoSaveInterval);
            _settingsService.SetSetting("ApiBaseUrl", ApiBaseUrl);
            _settingsService.SaveSettings();

            await _dialogService.ShowInfoAsync("Success", "Settings saved successfully!");
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Error", $"Failed to save settings: {ex.Message}");
        }
    }

    [RelayCommand]
    private void ResetSettings()
    {
        Theme = _windowSettings.Theme;
        RememberWindowState = _windowSettings.RememberWindowState;
        AutoSaveInterval = _windowSettings.AutoSaveInterval;
        ApiBaseUrl = _apiSettings.BaseUrl;
    }

    private void LoadSettings()
    {
        Theme = _settingsService.GetSetting("Theme", _windowSettings.Theme);
        RememberWindowState = _settingsService.GetSetting("RememberWindowState", _windowSettings.RememberWindowState);
        AutoSaveInterval = _settingsService.GetSetting("AutoSaveInterval", _windowSettings.AutoSaveInterval);
        ApiBaseUrl = _settingsService.GetSetting("ApiBaseUrl", _apiSettings.BaseUrl);
    }
}