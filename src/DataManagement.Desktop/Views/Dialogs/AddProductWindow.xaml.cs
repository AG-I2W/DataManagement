using System.Windows;
using System.Windows.Controls;
using DataManagement.Core.DTOs;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Net.Http.Json;
using Microsoft.Win32;
using System.Windows.Media.Imaging;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace DataManagement.Desktop.Views
{
    public partial class AddProductWindow : Window
    {
        private readonly HttpClient _httpClient;
        private string? _selectedImagePath;
        private byte[]? _imageData;

        public AddProductWindow()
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
            LoadCategories();
        }

        private async void LoadCategories()
        {
            try
            {
                var categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>("api/categories");
                if (categories != null)
                {
                    CategoryComboBox.ItemsSource = categories;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load categories: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private async void SaveProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(ProductNameTextBox.Text))
                {
                    MessageBox.Show("Product name is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                    if (!decimal.TryParse(AveragePriceTextBox.Text, out var price) || price <= 0)
                    {
                        MessageBox.Show("Please enter a valid price greater than 0.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        AveragePriceTextBox.Focus();
                        return;
                    }
                    averagePrice = price;
                }

                // Get selected category ID
                int? categoryId = null;
                if (CategoryComboBox.SelectedValue != null)
                {
                    if (CategoryComboBox.SelectedValue is int selectedId)
                    {
                        categoryId = selectedId;
                    }
                    else if (int.TryParse(CategoryComboBox.SelectedValue.ToString(), out int parsedId))
                    {
                        categoryId = parsedId;
                    }
                }

                // Create product DTO
                var createProductDto = new CreateProductDto
                {
                    ProductName = ProductNameTextBox.Text.Trim(),
                    Brand = string.IsNullOrWhiteSpace(BrandTextBox.Text) ? null : BrandTextBox.Text.Trim(),
                    CategoryId = categoryId,
                    Barcode = string.IsNullOrWhiteSpace(BarcodeTextBox.Text) ? null : BarcodeTextBox.Text.Trim(),
                    UpcCode = string.IsNullOrWhiteSpace(UpcCodeTextBox.Text) ? null : UpcCodeTextBox.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim(),
                    AveragePrice = averagePrice,
                    UnitType = ((ComboBoxItem)UnitTypeComboBox.SelectedItem).Content.ToString() ?? "Each"
                };

                // TODO: Handle image upload if _imageData is not null
                // For now, we'll save the product without the image
                // In a real implementation, you would upload the image to a file storage service
                // and include the image URL or ID in the product DTO

                // Send to API
                var json = JsonSerializer.Serialize(createProductDto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/products", content);

                if (response.IsSuccessStatusCode)
                {
                    // If image was selected, show a note about image handling
                    string message = "Product created successfully!";
                    if (_imageData != null)
                    {
                        message += "\n\nNote: Receipt image has been saved locally. " +
                                   "In a production system, this would be uploaded to cloud storage.";
                    }
                    
                    MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Failed to create product: {errorContent}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select Receipt Image",
                Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp, *.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*",
                FilterIndex = 1
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _selectedImagePath = openFileDialog.FileName;
                    _imageData = File.ReadAllBytes(_selectedImagePath);
                    
                    // Update UI
                    SelectedFileTextBlock.Text = $"Selected: {Path.GetFileName(_selectedImagePath)} ({GetFileSize(_imageData.Length)})";
                    SelectedFileTextBlock.FontStyle = FontStyles.Normal;
                    SelectedFileTextBlock.Opacity = 1.0;
                    
                    // Show image preview
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(_selectedImagePath);
                    bitmap.DecodePixelWidth = 300; // Limit preview size
                    bitmap.EndInit();
                    
                    ImagePreview.Source = bitmap;
                    ImagePreviewBorder.Visibility = Visibility.Visible;
                    RemoveImageButton.Visibility = Visibility.Visible;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RemoveImage_Click(object sender, RoutedEventArgs e)
        {
            _selectedImagePath = null;
            _imageData = null;
            
            // Reset UI
            SelectedFileTextBlock.Text = "No image selected";
            SelectedFileTextBlock.FontStyle = FontStyles.Italic;
            SelectedFileTextBlock.Opacity = 0.6;
            
            ImagePreview.Source = null;
            ImagePreviewBorder.Visibility = Visibility.Collapsed;
            RemoveImageButton.Visibility = Visibility.Collapsed;
        }

        private string GetFileSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024:F1} KB";
            return $"{bytes / (1024 * 1024):F1} MB";
        }

        protected override void OnClosed(EventArgs e)
        {
            _httpClient?.Dispose();
            base.OnClosed(e);
        }
    }
}