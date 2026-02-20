using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;

namespace DataManagement.Desktop.Views
{
    public partial class EditStoreWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly int _storeId;
        private StoreDto? _currentStore;

        public EditStoreWindow(int storeId)
        {
            InitializeComponent();
            _storeId = storeId;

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

            LoadStoreAsync();
        }

        private async void LoadStoreAsync()
        {
            try
            {
                LoadingPanel.Visibility = Visibility.Visible;

                var response = await _httpClient.GetAsync($"api/stores/{_storeId}");
                if (response.IsSuccessStatusCode)
                {
                    _currentStore = await response.Content.ReadFromJsonAsync<StoreDto>();

                    if (_currentStore != null)
                    {
                        // Populate form fields
                        StoreNameTextBox.Text = _currentStore.StoreName ?? string.Empty;
                        StoreAddressTextBox.Text = _currentStore.StoreAddress ?? string.Empty;
                        CityTextBox.Text = _currentStore.City ?? string.Empty;
                        StateTextBox.Text = _currentStore.State ?? string.Empty;
                        ZipCodeTextBox.Text = _currentStore.ZipCode ?? string.Empty;
                        PhoneNumberTextBox.Text = _currentStore.PhoneNumber ?? string.Empty;
                        EmailTextBox.Text = _currentStore.Email ?? string.Empty;
                        WebsiteTextBox.Text = _currentStore.Website ?? string.Empty;
                        IsActiveCheckBox.IsChecked = _currentStore.IsActive;

                        // Set Store Type
                        if (!string.IsNullOrEmpty(_currentStore.StoreType))
                        {
                            foreach (var item in StoreTypeComboBox.Items)
                            {
                                if (item is System.Windows.Controls.ComboBoxItem comboItem)
                                {
                                    if (comboItem.Content?.ToString() == _currentStore.StoreType)
                                    {
                                        StoreTypeComboBox.SelectedItem = comboItem;
                                        break;
                                    }
                                }
                            }
                        }

                        // Set Country
                        if (!string.IsNullOrEmpty(_currentStore.Country))
                        {
                            foreach (var item in CountryComboBox.Items)
                            {
                                if (item is System.Windows.Controls.ComboBoxItem comboItem)
                                {
                                    if (comboItem.Content?.ToString() == _currentStore.Country)
                                    {
                                        CountryComboBox.SelectedItem = comboItem;
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            CountryComboBox.SelectedIndex = 0; // Default to USA
                        }
                    }
                }
                else
                {
                    MessageBox.Show($"Failed to load store: {response.ReasonPhrase}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading store: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
            finally
            {
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        private async void UpdateStore_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(StoreNameTextBox.Text))
                {
                    MessageBox.Show("Please enter a store name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    StoreNameTextBox.Focus();
                    return;
                }

                // Validate email format if provided
                if (!string.IsNullOrWhiteSpace(EmailTextBox.Text) && !IsValidEmail(EmailTextBox.Text))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    EmailTextBox.Focus();
                    return;
                }

                LoadingPanel.Visibility = Visibility.Visible;

                var selectedStoreType = (StoreTypeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString();
                var selectedCountry = (CountryComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "USA";

                var updateDto = new UpdateStoreDto
                {
                    StoreName = StoreNameTextBox.Text.Trim(),
                    StoreType = selectedStoreType,
                    StoreAddress = string.IsNullOrWhiteSpace(StoreAddressTextBox.Text) ? null : StoreAddressTextBox.Text.Trim(),
                    City = string.IsNullOrWhiteSpace(CityTextBox.Text) ? null : CityTextBox.Text.Trim(),
                    State = string.IsNullOrWhiteSpace(StateTextBox.Text) ? null : StateTextBox.Text.Trim(),
                    ZipCode = string.IsNullOrWhiteSpace(ZipCodeTextBox.Text) ? null : ZipCodeTextBox.Text.Trim(),
                    Country = selectedCountry,
                    PhoneNumber = string.IsNullOrWhiteSpace(PhoneNumberTextBox.Text) ? null : PhoneNumberTextBox.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim(),
                    Website = string.IsNullOrWhiteSpace(WebsiteTextBox.Text) ? null : WebsiteTextBox.Text.Trim(),
                    IsActive = IsActiveCheckBox.IsChecked ?? true
                };

                var response = await _httpClient.PutAsJsonAsync($"api/stores/{_storeId}", updateDto);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Store updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Failed to update store: {error}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating store: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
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
    }
}