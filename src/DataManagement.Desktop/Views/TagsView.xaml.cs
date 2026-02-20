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
    public partial class TagsView : UserControl, INotifyPropertyChanged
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

        public TagsView()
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
            LoadTagsAsync();
        }

        private async void LoadTagsAsync()
        {
            try
            {
                IsLoading = true;
                var tags = await _httpClient.GetFromJsonAsync<List<TagDto>>("api/tags");
                
                // Clear and update grid to force refresh
                TagsDataGrid.ItemsSource = null;
                TagsDataGrid.ItemsSource = tags;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tags: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void AddTag_Click(object sender, RoutedEventArgs e)
        {
            var addTagWindow = new AddTagWindow();
            if (addTagWindow.ShowDialog() == true)
            {
                LoadTagsAsync();
            }
        }

        private void EditTag_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int tagId)
            {
                var editTagWindow = new EditTagWindow(tagId);
                if (editTagWindow.ShowDialog() == true)
                {
                    LoadTagsAsync();
                }
            }
        }

        private async void DeleteTag_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int tagId)
            {
                var result = MessageBox.Show("Are you sure you want to delete this tag?", 
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var response = await _httpClient.DeleteAsync($"api/tags/{tagId}");
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Tag deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadTagsAsync();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete tag.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting tag: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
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
                
                if (TagTypeFilter.SelectedItem is ComboBoxItem typeItem && typeItem.Content.ToString() != "All Types")
                    queryParams.Add($"tagType={typeItem.Content}");

                var queryString = string.Join("&", queryParams);
                var url = $"api/tags{(queryParams.Any() ? "?" + queryString : "")}";
                
                var tags = await _httpClient.GetFromJsonAsync<List<TagDto>>(url);
                TagsDataGrid.ItemsSource = tags;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching tags: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void TagsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (TagsDataGrid.SelectedItem is TagDto tag)
            {
                var editTagWindow = new EditTagWindow(tag.TagId);
                if (editTagWindow.ShowDialog() == true)
                {
                    LoadTagsAsync();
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

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}