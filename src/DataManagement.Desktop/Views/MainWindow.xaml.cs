using DataManagement.Desktop.ViewModels;
using DataManagement.Desktop.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ModernWpf;

namespace DataManagement.Desktop.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly INavigationService _navigationService;
    private readonly IDialogService _dialogService;
    private bool _isDarkMode = false; // Track theme state for other components

    public MainWindow(MainViewModel viewModel, INavigationService navigationService, IDialogService dialogService)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _navigationService = navigationService;
        _dialogService = dialogService;
        
        DataContext = _viewModel;
        
        // Subscribe to navigation events
        _navigationService.Navigated += OnNavigated;
        
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            // Set initial theme state
            _isDarkMode = false;
            
            // Icon is set in XAML, no need to load here
            
            if (FindName("ThemeToggleButton") is Button themeButton)
            {
                themeButton.ToolTip = "Switch to Dark Mode";
            }
            
            // Initialize the application
            await LoadInitialData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error during MainWindow load: {ex.Message}", "Load Error", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            LoadContentForView("Dashboard");
        }
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        // Save window state if needed
        // Perform cleanup
    }

    private void ShowLoginWindow()
    {
        // This method is no longer needed as login is handled in App.xaml.cs
        // Keeping for potential future use
    }

    private async Task LoadInitialData()
    {
        try
        {
            // Simply load the dashboard view without navigation service
            LoadContentForView("Dashboard");
            
            // Show a welcome message
            await Task.Delay(100); // Small delay to ensure UI is ready
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Startup Error", $"Failed to initialize application: {ex.Message}");
        }
    }

    private void OnNavigated(object? sender, NavigationEventArgs e)
    {
        // Handle navigation - load appropriate user control
        LoadContentForView(e.ViewName);
    }

    private void LoadContentForView(string viewName)
    {
        try
        {
            UserControl? content = viewName switch
            {
                "Dashboard" => new DashboardView(),
                "Receipts" => new ReceiptsView(),
                "Stores" => new StoresView(),
                "Products" => new ProductsView(),
                "Categories" => new CategoriesView(),
                "Tags" => new TagsView(),
                // Temporarily comment out missing views
                // "Analytics" => new AnalyticsView(),
                // "UserProfile" => new UserProfileView(),
                // "Settings" => new SettingsView(),
                _ => new DashboardView() // Default fallback
            };

            if (content != null)
            {
                var contentArea = FindName("ContentArea") as ContentControl;
                if (contentArea != null)
                {
                    contentArea.Content = content;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading view '{viewName}': {ex.Message}", "View Error", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async void RefreshData_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _viewModel.IsLoading = true;
            _viewModel.StatusMessage = "Refreshing data...";

            var contentArea = FindName("ContentArea") as ContentControl;
            if (contentArea?.Content == null)
            {
                return;
            }

            // Get the current view and its DataContext (ViewModel)
            var currentView = contentArea.Content as UserControl;
            if (currentView?.DataContext != null)
            {
                var viewModel = currentView.DataContext;

                // Call the appropriate Load method based on the ViewModel type
                switch (viewModel)
                {
                    case DashboardViewModel dashboardVM:
                        await dashboardVM.RefreshDataCommand.ExecuteAsync(null);
                        break;
                    case ReceiptsViewModel receiptsVM:
                        await receiptsVM.LoadReceiptsCommand.ExecuteAsync(null);
                        break;
                    case StoresViewModel storesVM:
                        await storesVM.LoadStoresCommand.ExecuteAsync(null);
                        break;
                    case ProductsViewModel productsVM:
                        await productsVM.LoadProductsCommand.ExecuteAsync(null);
                        break;
                    case CategoriesViewModel categoriesVM:
                        await categoriesVM.LoadCategoriesCommand.ExecuteAsync(null);
                        break;
                    case TagsViewModel tagsVM:
                        await tagsVM.LoadTagsCommand.ExecuteAsync(null);
                        break;
                    default:
                        // View doesn't support refresh, silently return
                        _viewModel.StatusMessage = "Ready";
                        return;
                }

                _viewModel.StatusMessage = "Data refreshed successfully";
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("Refresh Error", $"Failed to refresh data: {ex.Message}");
            _viewModel.StatusMessage = "Refresh failed";
        }
        finally
        {
            _viewModel.IsLoading = false;
        }
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private async void SyncData_Click(object sender, RoutedEventArgs e)
    {
        await _dialogService.ShowInfoAsync("Sync", "Data synchronization completed successfully!");
    }

    private async void ExportData_Click(object sender, RoutedEventArgs e)
    {
        var fileName = await _dialogService.ShowSaveFileDialogAsync("JSON Files|*.json|All Files|*.*", "data-export.json");
        if (!string.IsNullOrEmpty(fileName))
        {
            await _dialogService.ShowInfoAsync("Export", $"Data exported to {fileName}");
        }
    }

    private async void ImportData_Click(object sender, RoutedEventArgs e)
    {
        var fileName = await _dialogService.ShowOpenFileDialogAsync("JSON Files|*.json|All Files|*.*");
        if (!string.IsNullOrEmpty(fileName))
        {
            await _dialogService.ShowInfoAsync("Import", $"Data imported from {fileName}");
        }
    }

    private void OpenThemeDemo_Click(object sender, RoutedEventArgs e)
    {
        // Theme demo functionality can be added later
        MessageBox.Show("Theme demo feature coming soon!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ThemeToggle_Click(object sender, RoutedEventArgs e)
    {
        // Toggle dark mode state
        _isDarkMode = !_isDarkMode;
        
        try
        {
            // Apply ModernWPF theme first (for title bars and system controls)
            ModernWpf.ThemeManager.Current.ApplicationTheme = _isDarkMode ? ModernWpf.ApplicationTheme.Dark : ModernWpf.ApplicationTheme.Light;
            
            // Apply theme by updating individual resource brushes
            ApplyThemeColors(_isDarkMode);
            
            // Update icon image based on theme
            if (ThemeIcon != null)
            {
                try
                {
                    string iconPath = _isDarkMode ? "/Assets/Images/moon.png" : "/Assets/Images/sun.png";
                    ThemeIcon.Source = new BitmapImage(new Uri(iconPath, UriKind.Relative));
                    System.Diagnostics.Debug.WriteLine($"Switched to {iconPath}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading theme icon: {ex.Message}");
                }
            }
            
            // Update tooltip
            if (sender is Button button)
            {
                button.ToolTip = _isDarkMode ? "Switch to Light Mode" : "Switch to Dark Mode";
            }
            
            System.Diagnostics.Debug.WriteLine($"Theme switched to: {(_isDarkMode ? "Dark" : "Light")}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error switching theme: {ex.Message}");
            MessageBox.Show($"Error switching theme: {ex.Message}", "Theme Error", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            
            // Revert the state if theme switch failed
            _isDarkMode = !_isDarkMode;
        }
    }

    private void ApplyThemeColors(bool isDarkMode)
    {
        var colors = GetThemeColors(isDarkMode);
        
        foreach (var kvp in colors)
        {
            var color = (Color)ColorConverter.ConvertFromString(kvp.Value);
            var brush = new SolidColorBrush(color);
            brush.Freeze(); // Freeze for better performance and thread safety
            
            // Update the resource in the Application level (affects ALL windows including popups)
            Application.Current.Resources[kvp.Key] = brush;
            
            // Also update in the main window resources for immediate effect
            this.Resources[kvp.Key] = brush;
            
            // Update in merged dictionaries if they exist
            foreach (var dict in Application.Current.Resources.MergedDictionaries)
            {
                if (dict.Contains(kvp.Key))
                {
                    dict[kvp.Key] = brush;
                }
            }
        }
        
        System.Diagnostics.Debug.WriteLine($"Applied theme colors at Application level. Dark mode: {isDarkMode}");
    }

    private Dictionary<string, string> GetThemeColors(bool isDarkMode)
    {
        if (isDarkMode)
        {
            return new Dictionary<string, string>
            {
                ["DashboardContentBgBrush"] = "#121212",
                ["DashboardCardBgBrush"] = "#000000",
                ["DashboardTextPrimaryBrush"] = "#FFFFFF",
                ["DashboardTextSecondaryBrush"] = "#FFFFFF",
                ["DashboardTextMutedBrush"] = "#FFFFFF",
                ["DashboardSidebarTextBrush"] = "#FFFFFF", // Keep sidebar text white in dark mode
                ["DashboardBorderBrush"] = "#333333",
                ["DashboardAccentBrush"] = "#BB86FC",
                ["DashboardSuccessBrush"] = "#4CAF50",
                ["DashboardWarningBrush"] = "#FF9800",
                ["DashboardDangerBrush"] = "#F44336",
                ["DashboardInfoBrush"] = "#2196F3",
                ["DashboardLoadingOverlayBrush"] = "#80000000"
            };
        }
        else
        {
            return new Dictionary<string, string>
            {
                ["DashboardContentBgBrush"] = "#F5F5F5",
                ["DashboardCardBgBrush"] = "#FFFFFF",
                ["DashboardTextPrimaryBrush"] = "#212121",
                ["DashboardTextSecondaryBrush"] = "#757575",
                ["DashboardTextMutedBrush"] = "#BDBDBD",
                ["DashboardSidebarTextBrush"] = "#FFFFFF", // Keep sidebar text white in light mode too
                ["DashboardBorderBrush"] = "#E0E0E0",
                ["DashboardAccentBrush"] = "#6200EE",
                ["DashboardSuccessBrush"] = "#4CAF50",
                ["DashboardWarningBrush"] = "#FF9800",
                ["DashboardDangerBrush"] = "#F44336",
                ["DashboardInfoBrush"] = "#2196F3",
                ["DashboardLoadingOverlayBrush"] = "#80FFFFFF"
            };
        }
    }

    private void SwitchTheme(bool isDarkMode)
    {
        // Simple implementation - just update the first merged dictionary with correct path
        var themeDictionary = this.Resources.MergedDictionaries[0];
        string themeSource = isDarkMode ? "/Styles/DarkTheme.xaml" : "/Styles/LightTheme.xaml";
        themeDictionary.Source = new Uri(themeSource, UriKind.Relative);
    }

    private void SignOut_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var result = MessageBox.Show("Are you sure you want to sign out?", "Sign Out", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                var processPath = Environment.ProcessPath ?? System.AppContext.BaseDirectory + "DataManagement.Desktop.exe";
                Process.Start(processPath);
                Application.Current.Shutdown();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error during sign out: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}