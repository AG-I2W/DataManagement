using System.ComponentModel;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace DataManagement.Desktop.Views
{
    /// <summary>
    /// Converter that inverts boolean to visibility (True = Collapsed, False = Visible)
    /// </summary>
    public class InverseBooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? Visibility.Collapsed : Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public partial class CategoriesView : UserControl, INotifyPropertyChanged
    {
        private readonly HttpClient _httpClient;
        private bool _isLoading = false;

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public CategoriesView()
        {
            InitializeComponent();
            
            // Get base URL from configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .Build();
            
            var baseUrl = configuration.GetValue<string>("ApiSettings:BaseUrl") ?? "http://localhost:5094";
            
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseUrl + "/");
            DataContext = this;
            LoadCategoriesAsync();
        }

        private async void LoadCategoriesAsync()
        {
            try
            {
                IsLoading = true;
                // Load all categories including inactive ones
                var categories = await _httpClient.GetFromJsonAsync<List<CategoryHierarchyDTO>>("api/categories/hierarchy?activeOnly=false");
                
                // Clear and refresh to ensure UI updates
                CategoriesTreeView.ItemsSource = null;
                CategoriesTreeView.ItemsSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            var addCategoryWindow = new AddCategoryWindow();
            if (addCategoryWindow.ShowDialog() == true)
            {
                LoadCategoriesAsync();
            }
        }

        private void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int categoryId)
            {
                var editCategoryWindow = new EditCategoryWindow(categoryId);
                if (editCategoryWindow.ShowDialog() == true)
                {
                    LoadCategoriesAsync();
                }
            }
        }

        private async void DeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int categoryId)
            {
                var result = MessageBox.Show("Are you sure you want to delete this category? All subcategories will also be deleted.", 
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var response = await _httpClient.DeleteAsync($"api/categories/{categoryId}");
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Category deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadCategoriesAsync();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete category.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting category: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                LoadCategoriesAsync();
                return;
            }

            try
            {
                IsLoading = true;
                // Include inactive categories in search results
                var categories = await _httpClient.GetFromJsonAsync<List<CategoryHierarchyDTO>>($"api/categories/hierarchy?search={Uri.EscapeDataString(SearchTextBox.Text)}&activeOnly=false");
                CategoriesTreeView.ItemsSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching categories: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void CategoriesTreeView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (CategoriesTreeView.SelectedItem is CategoryHierarchyDTO category)
            {
                var editCategoryWindow = new EditCategoryWindow(category.CategoryId);
                if (editCategoryWindow.ShowDialog() == true)
                {
                    LoadCategoriesAsync();
                }
            }
        }

        private async void ActivateCategory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int categoryId)
            {
                var result = MessageBox.Show("Are you sure you want to activate this category?", 
                    "Confirm Activate", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Call PATCH endpoint to activate
                        var response = await _httpClient.PatchAsync($"api/categories/{categoryId}/activate", null);
                        
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Category activated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadCategoriesAsync();
                        }
                        else
                        {
                            MessageBox.Show($"Failed to activate category. Status: {response.StatusCode}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error activating category: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void CategoriesTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            // Handle selection change if needed
        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Search_Click(sender, e);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            Search_Click(sender, e);
        }

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}