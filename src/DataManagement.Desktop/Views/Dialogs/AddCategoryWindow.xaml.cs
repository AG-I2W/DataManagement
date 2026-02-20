using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;

namespace DataManagement.Desktop.Views
{
    public partial class AddCategoryWindow : Window
    {
        private readonly HttpClient _httpClient;

        public AddCategoryWindow()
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
            
            LoadParentCategoriesAsync();
        }

        private async void LoadParentCategoriesAsync()
        {
            try
            {
                var categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>("api/categories");
                if (categories != null)
                {
                    // Add "None" option for root categories
                    var allCategories = new List<CategoryDto> 
                    { 
                        new CategoryDto { CategoryId = 0, CategoryName = "None (Root Category)" } 
                    };
                    allCategories.AddRange(categories);
                    
                    ParentCategoryComboBox.ItemsSource = allCategories;
                    ParentCategoryComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading categories: {ex.Message}");
            }
        }

        private async void SaveCategory_Click(object sender, RoutedEventArgs e)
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

                // Create category DTO
                var createCategoryDto = new CreateCategoryDto
                {
                    CategoryName = CategoryNameTextBox.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim(),
                    ParentCategoryId = ParentCategoryComboBox.SelectedValue as int? == 0 ? null : ParentCategoryComboBox.SelectedValue as int?
                };

                // Send to API
                var response = await _httpClient.PostAsJsonAsync("api/categories", createCategoryDto);
                
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Category saved successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error saving category: {errorContent}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving category: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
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