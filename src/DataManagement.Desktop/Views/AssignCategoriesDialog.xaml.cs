using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using DataManagement.Core.DTOs;

namespace DataManagement.Desktop.Views
{
    public partial class AssignCategoriesDialog : Window
    {
        private readonly HttpClient _httpClient;
        private readonly int _productId;
        private readonly string _productName;
        private List<CategoryDto> _allCategories = new();
        private HashSet<int> _selectedCategoryIds = new();
        private Dictionary<int, CheckBox> _categoryCheckBoxes = new();

        public bool CategoriesAssigned { get; private set; }

        public AssignCategoriesDialog(HttpClient httpClient, int productId, string productName)
        {
            InitializeComponent();
            _httpClient = httpClient;
            _productId = productId;
            _productName = productName;

            ProductNameText.Text = $"Product: {productName}";
            Loaded += AssignCategoriesDialog_Loaded;
        }

        private async void AssignCategoriesDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadCategoriesAsync();
            await LoadProductCategoriesAsync();
        }

        private async System.Threading.Tasks.Task LoadCategoriesAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<CategoryDto>>($"api/categories?activeOnly=false");
                if (response != null)
                {
                    _allCategories = response.OrderBy(c => c.CategoryName).ToList();
                    RenderCategories(_allCategories);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadProductCategoriesAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<CategoryDto>>($"api/products/{_productId}/categories");
                if (response != null)
                {
                    _selectedCategoryIds = response.Select(c => c.CategoryId).ToHashSet();
                    UpdateCheckBoxStates();
                }
            }
            catch (Exception ex)
            {
                // Product might not have any categories yet, which is fine
                System.Diagnostics.Debug.WriteLine($"Note: Could not load product categories: {ex.Message}");
            }
        }

        private void RenderCategories(List<CategoryDto> categories)
        {
            CategoriesPanel.Children.Clear();
            _categoryCheckBoxes.Clear();

            foreach (var category in categories)
            {
                var checkBox = new CheckBox
                {
                    Content = category.CategoryName,
                    Tag = category.CategoryId,
                    IsChecked = _selectedCategoryIds.Contains(category.CategoryId)
                };

                checkBox.Checked += CategoryCheckBox_CheckedChanged;
                checkBox.Unchecked += CategoryCheckBox_CheckedChanged;

                _categoryCheckBoxes[category.CategoryId] = checkBox;
                CategoriesPanel.Children.Add(checkBox);
            }
        }

        private void UpdateCheckBoxStates()
        {
            foreach (var kvp in _categoryCheckBoxes)
            {
                kvp.Value.IsChecked = _selectedCategoryIds.Contains(kvp.Key);
            }
        }

        private void CategoryCheckBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.Tag is int categoryId)
            {
                if (checkBox.IsChecked == true)
                {
                    _selectedCategoryIds.Add(categoryId);
                }
                else
                {
                    _selectedCategoryIds.Remove(categoryId);
                }
            }
        }

        private void SearchBox_TextChanged(ModernWpf.Controls.AutoSuggestBox sender, ModernWpf.Controls.AutoSuggestBoxTextChangedEventArgs args)
        {
            var searchText = sender.Text?.ToLower() ?? "";
            
            if (string.IsNullOrWhiteSpace(searchText))
            {
                RenderCategories(_allCategories);
            }
            else
            {
                var filtered = _allCategories
                    .Where(c => c.CategoryName.ToLower().Contains(searchText) ||
                               (c.Description?.ToLower().Contains(searchText) ?? false))
                    .ToList();
                RenderCategories(filtered);
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var categoryIds = _selectedCategoryIds.ToList();
                
                var response = await _httpClient.PostAsJsonAsync(
                    $"api/products/{_productId}/categories",
                    categoryIds);

                if (response.IsSuccessStatusCode)
                {
                    CategoriesAssigned = true;
                    MessageBox.Show($"Successfully assigned {categoryIds.Count} categories to product.", 
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error assigning categories: {error}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error assigning categories: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
