using DataManagement.Desktop.ViewModels;
using DataManagement.Desktop.Services;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;

namespace DataManagement.Desktop.Views;

/// <summary>
/// Interaction logic for LoginWindow.xaml
/// </summary>
public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;
    private bool _isRegisterMode = false;

    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        
        // Initialize UI state
        SetLoginMode(true); // Start in login mode
        
        Loaded += LoginWindow_Loaded;
    }

    private void LoginWindow_Loaded(object sender, RoutedEventArgs e)
    {
        // Subscribe to authentication events
        if (_viewModel != null)
        {
            // Listen for successful login to close the window
            _viewModel.LoginSuccessful += OnLoginSuccessful;
            
            // Subscribe to property changes for loading state
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
        }
        
        // Set focus to username field
        if (UsernameTextBox != null)
        {
            UsernameTextBox.Focus();
        }
    }

    private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(_viewModel.IsLoading))
        {
            UpdateLoadingVisibility();
        }
        else if (e.PropertyName == nameof(_viewModel.ErrorMessage))
        {
            UpdateErrorVisibility();
        }
    }

    private void UpdateLoadingVisibility()
    {
        if (LoadingPanel != null && LoadingRing != null && _viewModel != null)
        {
            LoadingPanel.Visibility = _viewModel.IsLoading ? Visibility.Visible : Visibility.Collapsed;
            LoadingRing.IsActive = _viewModel.IsLoading;
        }
    }

    private void OnLoginSuccessful(object? sender, EventArgs e)
    {
        this.DialogResult = true;
        this.Close();
    }

    private void LoginMode_Checked(object sender, RoutedEventArgs e)
    {
        SetLoginMode(true);
    }

    private void RegisterMode_Checked(object sender, RoutedEventArgs e)
    {
        SetLoginMode(false);
    }

    private void SetLoginMode(bool isLoginMode)
    {
        _isRegisterMode = !isLoginMode;
        
        // Only update ViewModel if it's not null
        if (_viewModel != null)
        {
            _viewModel.IsLoginMode = isLoginMode;
        }

        // Update UI visibility (these should always be available after InitializeComponent)
        var visibility = isLoginMode ? Visibility.Collapsed : Visibility.Visible;
        
        // Add null checks for UI elements
        if (EmailLabel != null) EmailLabel.Visibility = visibility;
        if (EmailTextBox != null) EmailTextBox.Visibility = visibility;
        if (FirstNameLabel != null) FirstNameLabel.Visibility = visibility;
        if (FirstNameTextBox != null) FirstNameTextBox.Visibility = visibility;
        if (LastNameLabel != null) LastNameLabel.Visibility = visibility;
        if (LastNameTextBox != null) LastNameTextBox.Visibility = visibility;
        if (ConfirmPasswordLabel != null) ConfirmPasswordLabel.Visibility = visibility;
        if (ConfirmPasswordBox != null) ConfirmPasswordBox.Visibility = visibility;

        // Update button text
        if (ActionButton != null) ActionButton.Content = isLoginMode ? "Login" : "Register";
        if (ToggleButton != null) ToggleButton.Content = isLoginMode ? "Need an account? Register" : "Already have an account? Login";

        // Clear error message only if ViewModel is available
        if (_viewModel != null)
        {
            _viewModel.ErrorMessage = string.Empty;
            UpdateErrorVisibility();
        }
    }

    private async void ActionButton_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel == null) return;

        try
        {
                  if (_isRegisterMode)
            {
                await _viewModel.RegisterCommand.ExecuteAsync(null);
            }
            else
            {
                await _viewModel.LoginCommand.ExecuteAsync(null);
            }
        }
        catch (Exception ex)
        {
            if (_viewModel != null)
            {
                _viewModel.ErrorMessage = $"Operation failed: {ex.Message}";
                UpdateErrorVisibility();
            }
        }
    }

    private void ToggleButton_Click(object sender, RoutedEventArgs e)
    {
        LoginModeRadio.IsChecked = _isRegisterMode;
        RegisterModeRadio.IsChecked = !_isRegisterMode;
        SetLoginMode(_isRegisterMode);
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (_viewModel != null && sender is PasswordBox passwordBox)
        {
            _viewModel.Password = passwordBox.Password;
        }
    }

    private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (_viewModel != null && sender is PasswordBox passwordBox)
        {
            _viewModel.ConfirmPassword = passwordBox.Password;
        }
    }

    private void UpdateErrorVisibility()
    {
        if (ErrorBorder != null && ErrorTextBlock != null && _viewModel != null)
        {
            var hasError = !string.IsNullOrEmpty(_viewModel.ErrorMessage);
            ErrorBorder.Visibility = hasError ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    // This method would be called when authentication succeeds
    public void OnAuthenticationSuccess()
    {
        this.DialogResult = true;
        this.Close();
    }

    // This method would be called when authentication fails
    public void OnAuthenticationFailed(string errorMessage)
    {
        if (_viewModel != null)
        {
            _viewModel.ErrorMessage = errorMessage;
            UpdateErrorVisibility();
        }
    }
}