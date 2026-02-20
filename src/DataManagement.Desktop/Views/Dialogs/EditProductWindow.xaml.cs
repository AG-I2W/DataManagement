using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;

namespace DataManagement.Desktop.Views
{
    public partial class EditProductWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly int _productId;
        private ProductDto? _currentProduct;

        public EditProductWindow(int productId)
        {
            InitializeComponent();
            _productId = productId;

            // Configure HttpClient with appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .Build();

            var baseUrl = configuration.GetValue<string>("ApiSettings:BaseUrl") ?? "http://localhost:5094";
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl + "/")
            };

            LoadProductAsync();
            LoadCategoriesAsync();
        }

        private async void LoadProductAsync()
        {
            try
            {
                LoadingPanel.Visibility = Visibility.Visible;

                var response = await _httpClient.GetAsync($"api/products/{_productId}");
                if (response.IsSuccessStatusCode)
                {
                    _currentProduct = await response.Content.ReadFromJsonAsync<ProductDto>();

                    if (_currentProduct != null)
                    {
                        // Populate form fields
                        ProductNameTextBox.Text = _currentProduct.ProductName;
                        BrandTextBox.Text = _currentProduct.Brand ?? string.Empty;
                        BarcodeTextBox.Text = _currentProduct.Barcode ?? string.Empty;
                        UpcCodeTextBox.Text = _currentProduct.UpcCode ?? string.Empty;
                        AveragePriceTextBox.Text = _currentProduct.AveragePrice?.ToString("F2") ?? string.Empty;
                        DescriptionTextBox.Text = _currentProduct.Description ?? string.Empty;
                        IsActiveCheckBox.IsChecked = _currentProduct.IsActive;

                        // Set Unit Type
                        if (!string.IsNullOrEmpty(_currentProduct.UnitType))
                        {
                            foreach (var item in UnitTypeComboBox.Items)
                            {
                                if (item is System.Windows.Controls.ComboBoxItem comboItem)
                                {
                                    if (comboItem.Content?.ToString() == _currentProduct.UnitType)
                                    {
                                        UnitTypeComboBox.SelectedItem = comboItem;
                                        break;
                                    }
                                }
                            }
                        }

                        // Category will be set after LoadCategoriesAsync completes
                    }
                }
                else
                {
                    MessageBox.Show($"Failed to load product: {response.ReasonPhrase}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
            finally
            {
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        private async void LoadCategoriesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/categories");
                if (response.IsSuccessStatusCode)
                {
                    var categories = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();
                    if (categories != null)
                    {
                        CategoryComboBox.ItemsSource = categories.Where(c => c.IsActive).OrderBy(c => c.CategoryName).ToList();

                        // Set selected category if product is loaded
                        if (_currentProduct != null && _currentProduct.CategoryId.HasValue)
                        {
                            CategoryComboBox.SelectedValue = _currentProduct.CategoryId.Value;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void UpdateProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(ProductNameTextBox.Text))
                {
                    MessageBox.Show("Please enter a product name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    ProductNameTextBox.Focus();
                    return;
                }

                if (UnitTypeComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Please select a unit type.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    UnitTypeComboBox.Focus();
                    return;
                }

                // Validate price if provided
                decimal? averagePrice = null;
                if (!string.IsNullOrWhiteSpace(AveragePriceTextBox.Text))
                {
                    if (!decimal.TryParse(AveragePriceTextBox.Text, out var price) || price < 0)
                    {
                        MessageBox.Show("Please enter a valid price (must be a positive number).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        AveragePriceTextBox.Focus();
                        return;
                    }
                    averagePrice = price;
                }

                LoadingPanel.Visibility = Visibility.Visible;

                var selectedUnitType = (UnitTypeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString();
                
                // Get selected category ID
                int? selectedCategoryId = null;
                if (CategoryComboBox.SelectedValue != null)
                {
                    if (CategoryComboBox.SelectedValue is int categoryId)
                    {
                        selectedCategoryId = categoryId;
                    }
                    else if (int.TryParse(CategoryComboBox.SelectedValue.ToString(), out int parsedId))
                    {
                        selectedCategoryId = parsedId;
                    }
                }

                var updateDto = new
                {
                    ProductName = ProductNameTextBox.Text.Trim(),
                    Brand = string.IsNullOrWhiteSpace(BrandTextBox.Text) ? null : BrandTextBox.Text.Trim(),
                    CategoryId = selectedCategoryId,
                    Barcode = string.IsNullOrWhiteSpace(BarcodeTextBox.Text) ? null : BarcodeTextBox.Text.Trim(),
                    UpcCode = string.IsNullOrWhiteSpace(UpcCodeTextBox.Text) ? null : UpcCodeTextBox.Text.Trim(),
                    UnitType = selectedUnitType,
                    AveragePrice = averagePrice,
                    Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim(),
                    IsActive = IsActiveCheckBox.IsChecked ?? true
                };

                var response = await _httpClient.PutAsJsonAsync($"api/products/{_productId}", updateDto);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Product updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Failed to update product: {error}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
    }
}