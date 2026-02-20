using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DataManagement.Core.DTOs;
using DataManagement.Desktop.Views.Dialogs;
using DataManagement.Desktop.Services.Implementations;
using DataManagement.Desktop.Services;
using DataManagement.Desktop.Helpers;
using Microsoft.Win32;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace DataManagement.Desktop.Views
{
    public partial class ProductsView : UserControl, INotifyPropertyChanged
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

        public ProductsView()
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
            LoadProductsAsync();
            LoadCategoriesAsync();
        }

        private async void LoadProductsAsync()
        {
            try
            {
                IsLoading = true;
                var products = await _httpClient.GetFromJsonAsync<List<ProductDto>>("api/products");
                ProductsDataGrid.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void LoadCategoriesAsync()
        {
            try
            {
                var categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>("api/categories");
                if (categories != null)
                {
                    // CategoryFilter.ItemsSource = new[] { new CategoryDto { CategoryId = 0, CategoryName = "All Categories" } }.Concat(categories);
                    // CategoryFilter.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading categories: {ex.Message}");
            }
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var addProductWindow = new AddProductWindow();
            if (addProductWindow.ShowDialog() == true)
            {
                LoadProductsAsync();
            }
        }

        private async void ScanReceipt_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select Receipt Image to Scan",
                Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp, *.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*",
                FilterIndex = 1
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    IsLoading = true;
                    
                    // Read the image file
                    var imageData = File.ReadAllBytes(openFileDialog.FileName);
                    
                    // Process OCR and extract receipt data
                    var receiptData = await ProcessReceiptImageAsync(imageData, openFileDialog.FileName);
                    
                    if (receiptData != null)
                    {
                        // Show confirmation dialog with extracted data
                        var confirmDialog = new ReceiptConfirmationWindow(receiptData, imageData);
                        if (confirmDialog.ShowDialog() == true)
                        {
                            await SaveReceiptToDatabase(confirmDialog.ConfirmedReceiptData, imageData);
                            MessageBox.Show("Receipt processed and saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadProductsAsync(); // Refresh in case new products were added
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error processing receipt: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        private async Task<CreateReceiptDto?> ProcessReceiptImageAsync(byte[] imageData, string imagePath)
        {
            try
            {
                // Simulate OCR processing - In a real implementation, you would use:
                // - Azure Computer Vision OCR API
                // - Google Cloud Vision API  
                // - Tesseract OCR library
                // - AWS Textract
                
                await Task.Delay(2000); // Simulate processing time
                
                // Mock OCR results - replace with actual OCR implementation
                var mockReceiptData = new CreateReceiptDto
                {
                    PurchaseDate = DateTime.Now.Date,
                    TotalAmount = 45.67m,
                    SubtotalAmount = 42.50m,
                    TaxAmount = 3.17m,
                    DiscountAmount = 0m,
                    TipAmount = 0m,
                    PaymentMethod = "Credit Card",
                    ReceiptNumber = $"RCP{DateTime.Now:yyyyMMddHHmmss}",
                    CashierName = "John Doe",
                    Notes = $"Scanned from image: {Path.GetFileName(imagePath)}",
                    IsReturn = false
                };
                
                // In a real implementation, you would:
                // 1. Send image to OCR service
                // 2. Parse text to extract:
                //    - Store name and find matching StoreId
                //    - Total amount, subtotal, tax
                //    - Date and time
                //    - Payment method
                //    - Individual items
                // 3. Handle errors and validation
                
                return mockReceiptData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"OCR processing failed: {ex.Message}", "OCR Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
        }

        private async Task SaveReceiptToDatabase(CreateReceiptDto receiptData, byte[] imageData)
        {
            try
            {
                // Save receipt image to database first
                var imageId = await SaveReceiptImage(imageData);
                
                // Create receipt with image reference
                var json = JsonSerializer.Serialize(receiptData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/receipts", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var receiptResponse = await response.Content.ReadAsStringAsync();
                    var receipt = JsonSerializer.Deserialize<ReceiptDto>(receiptResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    
                    if (receipt != null && imageId.HasValue)
                    {
                        // Link the image to the receipt
                        await LinkImageToReceipt(receipt.ReceiptId, imageId.Value);
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Failed to save receipt: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database save failed: {ex.Message}");
            }
        }

        private async Task<int?> SaveReceiptImage(byte[] imageData)
        {
            try
            {
                // Create multipart form data for image upload
                using var formData = new MultipartFormDataContent();
                var imageContent = new ByteArrayContent(imageData);
                imageContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                formData.Add(imageContent, "image", $"receipt_{DateTime.Now:yyyyMMddHHmmss}.jpg");
                
                var response = await _httpClient.PostAsync("api/receipt-images", formData);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var imageResult = JsonSerializer.Deserialize<Dictionary<string, object>>(responseContent);
                    
                    if (imageResult?.ContainsKey("imageId") == true)
                    {
                        return Convert.ToInt32(imageResult["imageId"]);
                    }
                }
                
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Image save failed: {ex.Message}");
                return null;
            }
        }

        private async Task LinkImageToReceipt(int receiptId, int imageId)
        {
            try
            {
                var linkData = new { ReceiptId = receiptId, ImageId = imageId };
                var json = JsonSerializer.Serialize(linkData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                await _httpClient.PostAsync($"api/receipts/{receiptId}/images/{imageId}", content);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to link image to receipt: {ex.Message}");
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int productId)
            {
                var editProductWindow = new EditProductWindow(productId);
                if (editProductWindow.ShowDialog() == true)
                {
                    LoadProductsAsync();
                }
            }
        }

        private async void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int productId)
            {
                var result = MessageBox.Show("Are you sure you want to delete this product?", 
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var response = await _httpClient.DeleteAsync($"api/products/{productId}");
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadProductsAsync();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete product.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ViewReceipts_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ProductDto product)
            {
                var dialog = new ProductReceiptsDialog(_httpClient, product.ProductId, product.ProductName);
                dialog.Owner = Window.GetWindow(this);
                dialog.ShowDialog();
            }
        }

        private void AssignCategories_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ProductDto product)
            {
                var dialog = new AssignCategoriesDialog(_httpClient, product.ProductId, product.ProductName);
                dialog.Owner = Window.GetWindow(this);
                if (dialog.ShowDialog() == true && dialog.CategoriesAssigned)
                {
                    // Refresh the products list
                    LoadProductsAsync();
                }
            }
        }

        private void ViewProduct_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ProductDto product)
            {
                var dialog = new ViewProductDialog(_httpClient, product.ProductId, product.ProductName);
                dialog.Owner = Window.GetWindow(this);
                dialog.ShowDialog();
            }
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IsLoading = true;
                var queryParams = new List<string>();
                
                if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
                    queryParams.Add($"search={Uri.EscapeDataString(SearchTextBox.Text)}");
                
                // if (CategoryFilter.SelectedValue is int categoryId && categoryId > 0)
                //     queryParams.Add($"categoryId={categoryId}");

                var queryString = string.Join("&", queryParams);
                var url = $"api/products{(queryParams.Any() ? "?" + queryString : "")}";
                
                var products = await _httpClient.GetFromJsonAsync<List<ProductDto>>(url);
                ProductsDataGrid.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching products: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ProductsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is ProductDto product)
            {
                // Open View Product dialog instead of Edit
                var viewDialog = new ViewProductDialog(_httpClient, product.ProductId, product.ProductName);
                viewDialog.Owner = Window.GetWindow(this);
                viewDialog.ShowDialog();
            }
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