using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DataManagement.Core.DTOs;
using DataManagement.Desktop.Views.Dialogs;

namespace DataManagement.Desktop.Views
{
    public partial class StoreReceiptsDialog : Window, INotifyPropertyChanged
    {
        private readonly HttpClient _httpClient;
        private readonly int _storeId;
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

        public StoreReceiptsDialog(int storeId, string storeName, HttpClient httpClient)
        {
            InitializeComponent();
            _storeId = storeId;
            _httpClient = httpClient;
            DataContext = this;

            StoreNameTextBlock.Text = $"Receipts for {storeName}";
            LoadReceiptsAsync();
        }

        private async void LoadReceiptsAsync()
        {
            try
            {
                IsLoading = true;

                var url = $"api/receipts?storeId={_storeId}";
                
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    ReceiptCountTextBlock.Text = "Error loading receipts.";
                    return;
                }

                var receipts = await response.Content.ReadFromJsonAsync<List<ReceiptDto>>();
                
                if (receipts == null || receipts.Count == 0)
                {
                    ReceiptCountTextBlock.Text = "No receipts found for this store.";
                    ReceiptsDataGrid.ItemsSource = new List<ReceiptWithProductsDto>();
                    return;
                }

                ReceiptCountTextBlock.Text = $"Found {receipts.Count} receipt(s)";

                // For each receipt, get the items and build product names
                var receiptsWithProducts = new List<ReceiptWithProductsDto>();

                foreach (var receipt in receipts)
                {
                    var receiptItems = await _httpClient.GetFromJsonAsync<List<ReceiptItemDto>>($"api/receipts/{receipt.ReceiptId}/items");
                    
                    var productNames = new List<string>();
                    int itemCount = 0;

                    if (receiptItems != null && receiptItems.Count > 0)
                    {
                        itemCount = receiptItems.Count;
                        
                        // Get product details for each item
                        foreach (var item in receiptItems)
                        {
                            if (item.ProductId.HasValue)
                            {
                                try
                                {
                                    var product = await _httpClient.GetFromJsonAsync<ProductDto>($"api/products/{item.ProductId.Value}");
                                    if (product != null)
                                    {
                                        productNames.Add($"{product.ProductName} (x{item.Quantity})");
                                    }
                                }
                                catch
                                {
                                    productNames.Add($"Product ID {item.ProductId.Value} (x{item.Quantity})");
                                }
                            }
                            else
                            {
                                productNames.Add($"{item.ItemName ?? "Unknown"} (x{item.Quantity})");
                            }
                        }
                    }

                    receiptsWithProducts.Add(new ReceiptWithProductsDto
                    {
                        ReceiptId = receipt.ReceiptId,
                        PurchaseDate = receipt.PurchaseDate,
                        TotalAmount = receipt.TotalAmount,
                        TaxAmount = receipt.TaxAmount,
                        ProductNames = productNames.Count > 0 ? string.Join(", ", productNames) : "No items",
                        ItemCount = itemCount,
                        HasImage = !string.IsNullOrEmpty(receipt.ImagePath) || !string.IsNullOrEmpty(receipt.ImageUrl)
                    });
                }

                ReceiptsDataGrid.ItemsSource = receiptsWithProducts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading receipts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                ReceiptCountTextBlock.Text = "Error loading receipts.";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ViewImage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                if (int.TryParse(button.Tag.ToString(), out int receiptId))
                {
                    try
                    {
                        var viewWindow = new ViewReceiptWindow(receiptId);
                        viewWindow.ShowDialog();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error opening receipt: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ReceiptWithProductsDto
    {
        public int ReceiptId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public string ProductNames { get; set; } = "";
        public int ItemCount { get; set; }
        public bool HasImage { get; set; }
    }
}
