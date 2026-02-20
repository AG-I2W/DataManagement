using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;

namespace DataManagement.Desktop.Views
{
    public partial class EditCategoryWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly int _categoryId;
        private CategoryDto? _currentCategory;

        public EditCategoryWindow(int categoryId)
        {
            InitializeComponent();
            _categoryId = categoryId;
            
            // Get base URL from configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .Build();
            
            var baseUrl = configuration.GetValue<string>("ApiSettings:BaseUrl") ?? "http://localhost:5094";
            
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseUrl + "/");
            
            LoadCategoryAsync();
        }

        private async void LoadCategoryAsync()
        {
            try
            {
                LoadingPanel.Visibility = Visibility.Visible;
                
                // Load the category data
                _currentCategory = await _httpClient.GetFromJsonAsync<CategoryDto>($"api/categories/{_categoryId}");
                
                if (_currentCategory != null)
                {
                    // Populate form fields
                    CategoryNameTextBox.Text = _currentCategory.CategoryName;
                    DescriptionTextBox.Text = _currentCategory.Description ?? string.Empty;
                    IsActiveCheckBox.IsChecked = _currentCategory.IsActive;
                    
                    // Load parent categories
                    await LoadParentCategoriesAsync();
                }
                else
                {
                    MessageBox.Show("Category not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading category: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
            finally
            {
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        private async Task LoadParentCategoriesAsync()
        {
            try
            {
                var categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>("api/categories");
                if (categories != null)
                {
                    // Filter out the current category and its descendants to prevent circular references
                    var availableCategories = categories.Where(c => c.CategoryId != _categoryId).ToList();
                    
                    // Add "None" option for root categories
                    var allCategories = new List<CategoryDto> 
                    { 
                        new CategoryDto { CategoryId = 0, CategoryName = "None (Root Category)" } 
                    };
                    allCategories.AddRange(availableCategories);
                    
                    ParentCategoryComboBox.ItemsSource = allCategories;
                    
                    // Select current parent category
                    if (_currentCategory?.ParentCategoryId.HasValue == true)
                    {
                        ParentCategoryComboBox.SelectedValue = _currentCategory.ParentCategoryId.Value;
                    }
                    else
                    {
                        ParentCategoryComboBox.SelectedIndex = 0; // Select "None"
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading parent categories: {ex.Message}");
            }
        }

        private async void UpdateCategory_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(CategoryNameTextBox.Text))
                {
                    MessageBox.Show("Please enter a category name.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                LoadingPanel.Visibility = Visibility.Visible;

                // Create update DTO
                var updateCategoryDto = new UpdateCategoryDto
                {
                    CategoryName = CategoryNameTextBox.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) 
                        ? null 
                        : DescriptionTextBox.Text.Trim(),
                    ParentCategoryId = ParentCategoryComboBox.SelectedValue as int? == 0 
                        ? null 
                        : ParentCategoryComboBox.SelectedValue as int?,
                    IsActive = IsActiveCheckBox.IsChecked ?? true
                };

                // Send to API
                var response = await _httpClient.PutAsJsonAsync($"api/categories/{_categoryId}", updateCategoryDto);
                
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Category updated successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error updating category: {errorContent}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating category: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _httpClient?.Dispose();
            base.OnClosed(e);
        }
    }
}
