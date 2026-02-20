using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Text.RegularExpressions;

namespace DataManagement.Desktop.Views
{
    public partial class AddStoreWindow : Window
    {
        private readonly HttpClient _httpClient;

        public AddStoreWindow()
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
            
            // Set default values
            StoreTypeComboBox.SelectedIndex = 0; // Default to Grocery Store
            CountryComboBox.SelectedIndex = 0; // Default to USA
        }

        private async void SaveStore_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(StoreNameTextBox.Text))
                {
                    MessageBox.Show("Please enter a store name.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Validate email format if provided
                if (!string.IsNullOrWhiteSpace(EmailTextBox.Text) && !IsValidEmail(EmailTextBox.Text))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create store DTO
                var createStoreDto = new CreateStoreDto
                {
                    StoreName = StoreNameTextBox.Text.Trim(),
                    StoreType = StoreTypeComboBox.SelectedItem != null ? 
                        ((System.Windows.Controls.ComboBoxItem)StoreTypeComboBox.SelectedItem).Content.ToString() : null,
                    StoreAddress = string.IsNullOrWhiteSpace(StoreAddressTextBox.Text) ? null : StoreAddressTextBox.Text.Trim(),
                    City = string.IsNullOrWhiteSpace(CityTextBox.Text) ? null : CityTextBox.Text.Trim(),
                    State = string.IsNullOrWhiteSpace(StateTextBox.Text) ? null : StateTextBox.Text.Trim(),
                    ZipCode = string.IsNullOrWhiteSpace(ZipCodeTextBox.Text) ? null : ZipCodeTextBox.Text.Trim(),
                    Country = CountryComboBox.SelectedItem != null ? 
                        ((System.Windows.Controls.ComboBoxItem)CountryComboBox.SelectedItem).Content.ToString() ?? "USA" : "USA",
                    PhoneNumber = string.IsNullOrWhiteSpace(PhoneNumberTextBox.Text) ? null : PhoneNumberTextBox.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim(),
                    Website = string.IsNullOrWhiteSpace(WebsiteTextBox.Text) ? null : WebsiteTextBox.Text.Trim()
                };

                // Send to API
                var response = await _httpClient.PostAsJsonAsync("api/stores", createStoreDto);
                
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Store saved successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error saving store: {errorContent}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving store: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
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