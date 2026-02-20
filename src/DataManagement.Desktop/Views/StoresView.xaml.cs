using System.ComponentModel;
using System.Linq;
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
    public partial class StoresView : UserControl, INotifyPropertyChanged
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

        public StoresView()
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
            LoadStoresAsync();
        }

        private async void LoadStoresAsync()
        {
            try
            {
                IsLoading = true;
                var stores = await _httpClient.GetFromJsonAsync<List<StoreDto>>("api/stores");
                StoresDataGrid.ItemsSource = stores;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading stores: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void AddStore_Click(object sender, RoutedEventArgs e)
        {
            var addStoreWindow = new AddStoreWindow();
            if (addStoreWindow.ShowDialog() == true)
            {
                LoadStoresAsync();
            }
        }

        private void EditStore_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int storeId)
            {
                var editStoreWindow = new EditStoreWindow(storeId);
                if (editStoreWindow.ShowDialog() == true)
                {
                    LoadStoresAsync();
                }
            }
        }

        private async void DeleteStore_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int storeId)
            {
                var result = MessageBox.Show("Are you sure you want to delete this store?", 
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var response = await _httpClient.DeleteAsync($"api/stores/{storeId}");
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Store deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadStoresAsync();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete store.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting store: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                LoadStoresAsync();
                return;
            }

            try
            {
                IsLoading = true;
                var stores = await _httpClient.GetFromJsonAsync<List<StoreDto>>($"api/stores?search={Uri.EscapeDataString(SearchTextBox.Text)}");
                StoresDataGrid.ItemsSource = stores;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching stores: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void StoresDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (StoresDataGrid.SelectedItem is StoreDto store)
            {
                var editStoreWindow = new EditStoreWindow(store.StoreId);
                if (editStoreWindow.ShowDialog() == true)
                {
                    LoadStoresAsync();
                }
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

        private void ViewReceipts_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int storeId)
            {
                var store = (StoresDataGrid.ItemsSource as List<StoreDto>)?.FirstOrDefault(s => s.StoreId == storeId);
                if (store != null)
                {
                    var receiptsDialog = new StoreReceiptsDialog(storeId, store.StoreName ?? "Store", _httpClient);
                    receiptsDialog.ShowDialog();
                }
            }
        }

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}