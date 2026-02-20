using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using DataManagement.Core.DTOs;

namespace DataManagement.Desktop.Views.Dialogs
{
    public partial class ProductReceiptsDialog : Window
    {
        private readonly HttpClient _httpClient;
        private readonly int _productId;
        private readonly string _productName;

        public ProductReceiptsDialog(HttpClient httpClient, int productId, string productName)
        {
            InitializeComponent();
            _httpClient = httpClient;
            _productId = productId;
            _productName = productName;

            Loaded += ProductReceiptsDialog_Loaded;
        }

        private async void ProductReceiptsDialog_Loaded(object sender, RoutedEventArgs e)
        {
            ProductNameText.Text = $"Receipts containing: {_productName}";
            await LoadReceiptsAsync();
        }

        private async Task LoadReceiptsAsync()
        {
            try
            {
                var receipts = await _httpClient.GetFromJsonAsync<List<ReceiptDto>>($"api/products/{_productId}/receipts");
                
                if (receipts != null)
                {
                    ReceiptsDataGrid.ItemsSource = receipts;
                    ReceiptCountText.Text = $"Found {receipts.Count} receipt(s)";
                }
                else
                {
                    ReceiptCountText.Text = "No receipts found";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading receipts: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                ReceiptCountText.Text = "Error loading receipts";
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
