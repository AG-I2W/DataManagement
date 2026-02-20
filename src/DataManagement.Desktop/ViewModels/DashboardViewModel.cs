using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataManagement.Desktop.Services;
using DataManagement.Core.DTOs;
using System.Collections.ObjectModel;

namespace DataManagement.Desktop.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private DashboardDataDTO? dashboardData;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private DateTime startDate = DateTime.Now.AddMonths(-1);

    [ObservableProperty]
    private DateTime endDate = DateTime.Now;

    public ObservableCollection<CategorySpendingDTO> TopCategories { get; } = new();
    public ObservableCollection<StoreSpendingDTO> TopStores { get; } = new();
    public ObservableCollection<MonthlySpendingDTO> MonthlySpending { get; } = new();

    public DashboardViewModel(IApiService apiService, IDialogService dialogService)
    {
        _apiService = apiService;
        _dialogService = dialogService;
    }

    // Parameterless constructor for design-time and fallback scenarios
    public DashboardViewModel() : this(null!, null!)
    {
        // Set default values for design-time
        IsLoading = false;
    }

    [RelayCommand]
    private async Task LoadDashboardDataAsync()
    {
        // Guard against null services (design-time scenario)
        if (_apiService == null || _dialogService == null)
        {
            IsLoading = false;
            return;
        }

        IsLoading = true;
        try
        {
            DashboardData = await _apiService.GetDashboardDataAsync(StartDate, EndDate);
            
            TopCategories.Clear();
            if (DashboardData.TopCategories != null)
            {
                foreach (var category in DashboardData.TopCategories.Take(5))
                {
                    TopCategories.Add(category);
                }
            }

            TopStores.Clear();
            if (DashboardData.TopStores != null)
            {
                foreach (var store in DashboardData.TopStores.Take(5))
                {
                    TopStores.Add(store);
                }
            }

            MonthlySpending.Clear();
            if (DashboardData.MonthlySpending != null)
            {
                foreach (var month in DashboardData.MonthlySpending.OrderBy(m => m.Year).ThenBy(m => m.Month))
                {
                    MonthlySpending.Add(month);
                }
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Error", $"Failed to load dashboard data: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task RefreshDataAsync()
    {
        await LoadDashboardDataAsync();
    }

    partial void OnStartDateChanged(DateTime value)
    {
        if (!IsLoading)
        {
            _ = LoadDashboardDataAsync();
        }
    }

    partial void OnEndDateChanged(DateTime value)
    {
        if (!IsLoading)
        {
            _ = LoadDashboardDataAsync();
        }
    }
}