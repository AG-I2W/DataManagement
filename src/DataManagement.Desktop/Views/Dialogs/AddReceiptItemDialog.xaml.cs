using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace DataManagement.Desktop.Views
{
    public partial class AddReceiptItemDialog : Window
    {
        private readonly HttpClient _httpClient;
        private List<ProductDto> _products = new();
        private int? _editingItemId; // Store the ItemId when editing
        public CreateReceiptItemDto? ReceiptItem { get; private set; }

        public AddReceiptItemDialog(CreateReceiptItemDto? itemToEdit = null)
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
            
            _ = LoadProductsAsync(); // Fire and forget
            
            // If editing, populate fields and store ItemId
            if (itemToEdit != null)
            {
                Title = "Edit Receipt Item";
                SaveButton.Content = "Update Item";
                _editingItemId = itemToEdit.ItemId; // Store the ItemId
                PopulateFields(itemToEdit);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var products = await _httpClient.GetFromJsonAsync<List<ProductDto>>("api/products");
                if (products != null)
                {
                    _products = products;
                    
                    // Add empty option at the beginning
                    var productList = new List<ProductDto> { new ProductDto { ProductId = 0, ProductName = "(No Product)" } };
                    productList.AddRange(products);
                    
                    ProductComboBox.ItemsSource = productList;
                    ProductComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void PopulateFields(CreateReceiptItemDto item)
        {
            if (item.ProductId.HasValue && item.ProductId.Value > 0)
            {
                ProductComboBox.SelectedValue = item.ProductId.Value;
            }
            
            ItemNameTextBox.Text = item.ItemName;
            QuantityTextBox.Text = item.Quantity.ToString("F2");
            UnitPriceTextBox.Text = item.UnitPrice.ToString("F2");
            DiscountTextBox.Text = item.DiscountAmount.ToString("F2");
            TaxTextBox.Text = item.TaxAmount.ToString("F2");
            ItemNotesTextBox.Text = item.ItemNotes ?? string.Empty;
        }

        private void ProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductComboBox.SelectedItem is ProductDto product && product.ProductId > 0)
            {
                // Auto-fill item name and price from product
                ItemNameTextBox.Text = product.ProductName;
                if (product.AveragePrice.HasValue && product.AveragePrice.Value > 0)
                {
                    UnitPriceTextBox.Text = product.AveragePrice.Value.ToString("F2");
                }
            }
        }

        private void CalculateTotal(object sender, TextChangedEventArgs e)
        {
            try
            {
                // Use 0 as default value if controls are not initialized yet
                decimal quantity = QuantityTextBox != null ? ParseDecimal(QuantityTextBox.Text) : 0;
                decimal unitPrice = UnitPriceTextBox != null ? ParseDecimal(UnitPriceTextBox.Text) : 0;
                decimal discount = DiscountTextBox != null ? ParseDecimal(DiscountTextBox.Text) : 0;
                decimal tax = TaxTextBox != null ? ParseDecimal(TaxTextBox.Text) : 0;

                decimal total = (quantity * unitPrice) - discount + tax;
                
                // Only update TotalPriceTextBlock if it's initialized
                if (TotalPriceTextBlock != null)
                {
                    TotalPriceTextBlock.Text = total.ToString("C2");
                }
            }
            catch
            {
                // Ignore calculation errors during typing
            }
        }

        private decimal ParseDecimal(string text)
        {
            return decimal.TryParse(text, out decimal result) ? result : 0;
        }

        private async void SaveItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(ItemNameTextBox.Text))
                {
                    MessageBox.Show("Please enter an item name.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(QuantityTextBox.Text, out decimal quantity) || quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid quantity.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(UnitPriceTextBox.Text, out decimal unitPrice) || unitPrice <= 0)
                {
                    MessageBox.Show("Please enter a valid unit price.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                decimal discount = ParseDecimal(DiscountTextBox.Text);
                decimal tax = ParseDecimal(TaxTextBox.Text);
                decimal totalPrice = (quantity * unitPrice) - discount + tax;

                if (totalPrice <= 0)
                {
                    MessageBox.Show("Total price must be greater than zero.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Get selected product ID or create new product
                int? productId = null;
                if (ProductComboBox.SelectedValue is int selectedProductId && selectedProductId > 0)
                {
                    productId = selectedProductId;
                }
                else
                {
                    // Check if item name matches an existing product (case-insensitive)
                    var itemName = ItemNameTextBox.Text.Trim();
                    var existingProduct = _products.FirstOrDefault(p => 
                        p.ProductName.Equals(itemName, StringComparison.OrdinalIgnoreCase));
                    
                    if (existingProduct != null)
                    {
                        // Use existing product
                        productId = existingProduct.ProductId;
                    }
                    else
                    {
                        // Create new product
                        var result = MessageBox.Show(
                            $"Product '{itemName}' does not exist. Create it?",
                            "Create Product",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question);
                        
                        if (result == MessageBoxResult.Yes)
                        {
                            productId = await CreateProductAsync(itemName, unitPrice);
                            if (!productId.HasValue)
                            {
                                MessageBox.Show("Failed to create product. Item will be added without product link.",
                                    "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                            }
                        }
                    }
                }

                ReceiptItem = new CreateReceiptItemDto
                {
                    ItemId = _editingItemId, // Preserve ItemId for updates
                    ProductId = productId,
                    ItemName = ItemNameTextBox.Text.Trim(),
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    TotalPrice = totalPrice,
                    DiscountAmount = discount,
                    TaxAmount = tax,
                    TaxRate = unitPrice > 0 ? (tax / (quantity * unitPrice)) * 100 : 0,
                    ItemNotes = string.IsNullOrWhiteSpace(ItemNotesTextBox.Text) ? null : ItemNotesTextBox.Text.Trim()
                };

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving item: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<int?> CreateProductAsync(string productName, decimal price)
        {
            try
            {
                var createProductDto = new CreateProductDto
                {
                    ProductName = productName,
                    AveragePrice = price,
                    UnitType = "Each"
                };

                var response = await _httpClient.PostAsJsonAsync("api/products", createProductDto);
                
                if (response.IsSuccessStatusCode)
                {
                    var createdProduct = await response.Content.ReadFromJsonAsync<ProductDto>();
                    if (createdProduct != null)
                    {
                        // Reload products to include the new one
                        await LoadProductsAsync();
                        return createdProduct.ProductId;
                    }
                }
                
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating product: {ex.Message}");
                return null;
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
