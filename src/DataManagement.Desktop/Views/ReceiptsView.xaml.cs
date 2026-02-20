using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace DataManagement.Desktop.Views
{
    public partial class ReceiptsView : UserControl, INotifyPropertyChanged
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

        public ReceiptsView()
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
            LoadReceiptsAsync();
            LoadStoresAsync();
        }

        private async void LoadReceiptsAsync()
        {
            try
            {
                IsLoading = true;
                var receipts = await _httpClient.GetFromJsonAsync<List<ReceiptDto>>("api/receipts");
                ReceiptsDataGrid.ItemsSource = receipts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading receipts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void LoadStoresAsync()
        {
            try
            {
                var stores = await _httpClient.GetFromJsonAsync<List<StoreDto>>("api/stores");
                if (stores != null)
                {
                    StoreFilter.ItemsSource = new[] { new StoreDto { StoreId = 0, StoreName = "All Stores" } }.Concat(stores);
                    StoreFilter.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading stores: {ex.Message}");
            }
        }

        private async void AddReceipt_Click(object sender, RoutedEventArgs e)
        {
            // Get the current user from the authentication service
            var app = Application.Current as App;
            var currentUser = app?.AuthenticationService?.CurrentUser;

            if (currentUser == null)
            {
                MessageBox.Show("You must be logged in to add receipts.", "Authentication Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Open the Add Receipt window with the current user ID
            var addReceiptWindow = new AddReceiptWindow(currentUser.UserId);
            if (addReceiptWindow.ShowDialog() == true)
            {
                LoadReceiptsAsync();
            }
        }

        private void ViewReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int receiptId)
            {
                var viewReceiptWindow = new ViewReceiptWindow(receiptId);
                viewReceiptWindow.ShowDialog();
            }
        }

        private void EditReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int receiptId)
            {
                var editReceiptWindow = new EditReceiptWindow(receiptId);
                if (editReceiptWindow.ShowDialog() == true)
                {
                    LoadReceiptsAsync();
                }
            }
        }

        private async void DeleteReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int receiptId)
            {
                var result = MessageBox.Show("Are you sure you want to delete this receipt?", 
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var response = await _httpClient.DeleteAsync($"api/receipts/{receiptId}");
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Receipt deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadReceiptsAsync();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete receipt.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting receipt: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ApplyFilters_Click(object sender, RoutedEventArgs e)
        {
            LoadFilteredReceiptsAsync();
        }

        private void ClearFilters_Click(object sender, RoutedEventArgs e)
        {
            StoreFilter.SelectedIndex = 0;
            FromDateFilter.SelectedDate = null;
            ToDateFilter.SelectedDate = null;
            PaymentMethodFilter.SelectedIndex = 0;
            LoadReceiptsAsync();
        }

        private async void LoadFilteredReceiptsAsync()
        {
            try
            {
                IsLoading = true;
                
                var queryParams = new List<string>();
                
                if (StoreFilter.SelectedValue is int storeId && storeId > 0)
                    queryParams.Add($"storeId={storeId}");
                
                if (FromDateFilter.SelectedDate.HasValue)
                    queryParams.Add($"startDate={FromDateFilter.SelectedDate:yyyy-MM-dd}");
                
                if (ToDateFilter.SelectedDate.HasValue)
                    queryParams.Add($"endDate={ToDateFilter.SelectedDate:yyyy-MM-dd}");
                
                if (PaymentMethodFilter.SelectedItem is ComboBoxItem paymentItem && paymentItem.Content.ToString() != "All")
                    queryParams.Add($"paymentMethod={paymentItem.Content}");

                var queryString = string.Join("&", queryParams);
                var url = $"api/receipts{(queryParams.Any() ? "?" + queryString : "")}";
                
                var receipts = await _httpClient.GetFromJsonAsync<List<ReceiptDto>>(url);
                ReceiptsDataGrid.ItemsSource = receipts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading filtered receipts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ReceiptsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ReceiptsDataGrid.SelectedItem is ReceiptDto receipt)
            {
                var detailWindow = new ReceiptDetailWindow(receipt.ReceiptId);
                detailWindow.ShowDialog();
            }
        }

        private System.Threading.CancellationTokenSource? _searchCancellation;

        private async void ProductSearchFilter_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Cancel any previous search
            _searchCancellation?.Cancel();
            _searchCancellation = new System.Threading.CancellationTokenSource();
            var token = _searchCancellation.Token;

            var searchText = ProductSearchFilter.Text?.Trim();

            // If search is empty, reload all receipts
            if (string.IsNullOrWhiteSpace(searchText))
            {
                ProductSearchResultCount.Text = "";
                LoadReceiptsAsync();
                return;
            }

            try
            {
                // Add a small delay to avoid too many API calls while typing
                await System.Threading.Tasks.Task.Delay(500, token);

                if (token.IsCancellationRequested) return;

                IsLoading = true;
                ProductSearchResultCount.Text = "Searching...";

                var url = $"api/receipts/search/byproduct?productName={Uri.EscapeDataString(searchText)}";
                var receipts = await _httpClient.GetFromJsonAsync<List<ReceiptDto>>(url, token);

                if (token.IsCancellationRequested) return;

                ReceiptsDataGrid.ItemsSource = receipts;
                ProductSearchResultCount.Text = receipts?.Count > 0 
                    ? $"Found {receipts.Count} receipt(s)" 
                    : "No receipts found";
            }
            catch (System.Threading.Tasks.TaskCanceledException)
            {
                // Ignore cancellation
            }
            catch (Exception ex)
            {
                ProductSearchResultCount.Text = "Search failed";
                System.Diagnostics.Debug.WriteLine($"Error searching receipts: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}