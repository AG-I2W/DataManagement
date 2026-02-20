using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using DataManagement.Core.DTOs;

namespace DataManagement.Desktop.Views.Dialogs
{
    public partial class ViewProductDialog : Window
    {
        private readonly HttpClient _httpClient;
        private readonly int _productId;
        private readonly string _productName;
        private List<ReceiptDto> _receipts = new();

        public ViewProductDialog(HttpClient httpClient, int productId, string productName)
        {
            InitializeComponent();
            _httpClient = httpClient;
            _productId = productId;
            _productName = productName;

            Loaded += ViewProductDialog_Loaded;
        }

        private async void ViewProductDialog_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Load product details
                await LoadProductDetails();

                // Load associated receipts
                await LoadReceipts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading product details: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadProductDetails()
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/products/{_productId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                    
                    if (product != null)
                    {
                        // Populate product details
                        ProductNameText.Text = product.ProductName ?? "N/A";
                        BrandText.Text = product.Brand ?? "N/A";
                        CategoryText.Text = product.CategoryName ?? "Uncategorized";
                        AvgPriceText.Text = product.AveragePrice.HasValue 
                            ? product.AveragePrice.Value.ToString("C") 
                            : "N/A";
                        BarcodeText.Text = product.Barcode ?? "N/A";
                        UnitTypeText.Text = product.UnitType ?? "N/A";
                    }
                }
                else
                {
                    MessageBox.Show("Failed to load product details.", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ViewProduct] Error loading product details: {ex.Message}");
                throw;
            }
        }

        private async System.Threading.Tasks.Task LoadReceipts()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[ViewProduct] Loading receipts for product ID: {_productId}");
                var response = await _httpClient.GetAsync($"api/products/{_productId}/receipts");
                
                System.Diagnostics.Debug.WriteLine($"[ViewProduct] API Response Status: {response.StatusCode}");
                
                if (response.IsSuccessStatusCode)
                {
                    _receipts = await response.Content.ReadFromJsonAsync<List<ReceiptDto>>() ?? new List<ReceiptDto>();
                    
                    ReceiptsDataGrid.ItemsSource = _receipts;
                    ReceiptCountText.Text = _receipts.Count.ToString();

                    // Show/hide empty state
                    if (_receipts.Count == 0)
                    {
                        ReceiptsDataGrid.Visibility = Visibility.Collapsed;
                        EmptyStatePanel.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        ReceiptsDataGrid.Visibility = Visibility.Visible;
                        EmptyStatePanel.Visibility = Visibility.Collapsed;
                    }

                    System.Diagnostics.Debug.WriteLine($"[ViewProduct] Loaded {_receipts.Count} receipts for product '{_productName}'");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"[ViewProduct] API Error - Status: {response.StatusCode}, Content: {errorContent}");
                    MessageBox.Show($"Failed to load receipts for this product.\n\nStatus: {response.StatusCode}\nError: {errorContent}", 
                        "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ViewProduct] Exception loading receipts: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[ViewProduct] Stack trace: {ex.StackTrace}");
                MessageBox.Show($"An error occurred while loading receipts:\n\n{ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ReceiptsDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ReceiptsDataGrid.SelectedItem is ReceiptDto receipt)
            {
                OpenReceiptDetails(receipt.ReceiptId);
            }
        }

        private void ViewReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int receiptId)
            {
                OpenReceiptDetails(receiptId);
            }
        }

        private void OpenReceiptDetails(int receiptId)
        {
            try
            {
                var viewReceiptWindow = new ViewReceiptWindow(receiptId);
                viewReceiptWindow.Owner = this;
                viewReceiptWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening receipt details: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
