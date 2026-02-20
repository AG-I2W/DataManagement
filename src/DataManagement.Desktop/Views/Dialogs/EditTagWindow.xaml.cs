using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DataManagement.Core.DTOs;
using DataManagement.Core.Enums;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace DataManagement.Desktop.Views
{
    public partial class EditTagWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly int _tagId;
        private TagDto? _currentTag;
        
        private readonly Dictionary<string, string> _colorHexMap = new()
        {
            { "Blue", "#0066CC" },
            { "Green", "#00AA00" },
            { "Orange", "#FF8800" },
            { "Purple", "#8800AA" },
            { "Red", "#CC0000" },
            { "Yellow", "#FFCC00" },
            { "Gray", "#808080" },
            { "Pink", "#FF66AA" },
            { "Cyan", "#00AAAA" }
        };

        public EditTagWindow(int tagId)
        {
            InitializeComponent();
            _tagId = tagId;
            
            // Get base URL from configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .Build();
            
            var baseUrl = configuration.GetValue<string>("ApiSettings:BaseUrl") ?? "http://localhost:5094";
            
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseUrl + "/");
            
            // Setup event handlers
            TagColorComboBox.SelectionChanged += TagColorComboBox_SelectionChanged;
            CustomColorTextBox.TextChanged += CustomColorTextBox_TextChanged;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadTagAsync();
        }

        private async Task LoadTagAsync()
        {
            try
            {
                LoadingPanel.Visibility = Visibility.Visible;
                FormPanel.Visibility = Visibility.Collapsed;
                ButtonPanel.Visibility = Visibility.Collapsed;

                var response = await _httpClient.GetAsync($"api/tags/{_tagId}");
                
                if (response.IsSuccessStatusCode)
                {
                    _currentTag = await response.Content.ReadFromJsonAsync<TagDto>();
                    
                    if (_currentTag != null)
                    {
                        // Populate form fields
                        TagNameTextBox.Text = _currentTag.TagName;
                        DescriptionTextBox.Text = _currentTag.Description ?? "";
                        IsGlobalCheckBox.IsChecked = _currentTag.IsGlobal;
                        IsActiveCheckBox.IsChecked = _currentTag.IsActive;
                        
                        // Set tag type
                        foreach (ComboBoxItem item in TagTypeComboBox.Items)
                        {
                            if (item.Content.ToString() == _currentTag.TagType)
                            {
                                TagTypeComboBox.SelectedItem = item;
                                break;
                            }
                        }
                        
                        // Set color
                        SetColorFromHex(_currentTag.Color);
                        
                        LoadingPanel.Visibility = Visibility.Collapsed;
                        FormPanel.Visibility = Visibility.Visible;
                        ButtonPanel.Visibility = Visibility.Visible;
                    }
                }
                else
                {
                    MessageBox.Show($"Error loading tag: {response.StatusCode}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tag: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private void SetColorFromHex(string hexColor)
        {
            // Check if it's a predefined color
            var predefinedColor = _colorHexMap.FirstOrDefault(kvp => 
                kvp.Value.Equals(hexColor, StringComparison.OrdinalIgnoreCase));
            
            if (!string.IsNullOrEmpty(predefinedColor.Key))
            {
                // It's a predefined color
                foreach (ComboBoxItem item in TagColorComboBox.Items)
                {
                    if (item.Content.ToString() == predefinedColor.Key)
                    {
                        TagColorComboBox.SelectedItem = item;
                        break;
                    }
                }
            }
            else
            {
                // It's a custom color
                foreach (ComboBoxItem item in TagColorComboBox.Items)
                {
                    if (item.Content.ToString() == "Custom")
                    {
                        TagColorComboBox.SelectedItem = item;
                        CustomColorTextBox.Text = hexColor;
                        break;
                    }
                }
            }
            
            UpdateColorPreview();
        }

        private void TagColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TagColorComboBox.SelectedItem != null)
            {
                var selectedColor = ((ComboBoxItem)TagColorComboBox.SelectedItem).Content.ToString();
                
                if (selectedColor == "Custom")
                {
                    CustomColorPanel.Visibility = Visibility.Visible;
                    UpdateColorPreview(CustomColorTextBox.Text);
                }
                else
                {
                    CustomColorPanel.Visibility = Visibility.Collapsed;
                    UpdateColorPreview();
                }
            }
        }

        private void CustomColorTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TagColorComboBox.SelectedItem != null)
            {
                var selectedColor = ((ComboBoxItem)TagColorComboBox.SelectedItem).Content.ToString();
                if (selectedColor == "Custom")
                {
                    UpdateColorPreview(CustomColorTextBox.Text);
                }
            }
        }

        private void UpdateColorPreview(string hexColor = null)
        {
            try
            {
                if (hexColor != null)
                {
                    // Custom color
                    var color = (Color)ColorConverter.ConvertFromString(hexColor);
                    ColorPreview.Fill = new SolidColorBrush(color);
                }
                else if (TagColorComboBox.SelectedItem != null)
                {
                    // Predefined color
                    var selectedColor = ((ComboBoxItem)TagColorComboBox.SelectedItem).Content.ToString();
                    if (_colorHexMap.ContainsKey(selectedColor))
                    {
                        var color = (Color)ColorConverter.ConvertFromString(_colorHexMap[selectedColor]);
                        ColorPreview.Fill = new SolidColorBrush(color);
                    }
                }
            }
            catch
            {
                // Invalid color, use default
                ColorPreview.Fill = new SolidColorBrush(Colors.Gray);
            }
        }

        private async void UpdateTag_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(TagNameTextBox.Text))
                {
                    MessageBox.Show("Please enter a tag name.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Get color value
                string colorValue = "#808080"; // Default gray
                if (TagColorComboBox.SelectedItem != null)
                {
                    var selectedColor = ((ComboBoxItem)TagColorComboBox.SelectedItem).Content.ToString();
                    if (selectedColor == "Custom")
                    {
                        colorValue = CustomColorTextBox.Text;
                        if (!IsValidHexColor(colorValue))
                        {
                            MessageBox.Show("Please enter a valid hex color (e.g., #FF0000).", "Validation Error", 
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }
                    else if (_colorHexMap.ContainsKey(selectedColor))
                    {
                        colorValue = _colorHexMap[selectedColor];
                    }
                }

                // Create update DTO
                var updateTagDto = new UpdateTagDto
                {
                    TagName = TagNameTextBox.Text.Trim(),
                    Color = colorValue,
                    Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim(),
                    TagType = TagTypeComboBox.SelectedItem != null ? 
                        ((ComboBoxItem)TagTypeComboBox.SelectedItem).Content.ToString() : "CUSTOM",
                    IsGlobal = IsGlobalCheckBox.IsChecked ?? false,
                    IsActive = IsActiveCheckBox.IsChecked ?? true
                };

                // Send to API
                var response = await _httpClient.PutAsJsonAsync($"api/tags/{_tagId}", updateTagDto);
                
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tag updated successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error updating tag: {errorContent}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating tag: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValidHexColor(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex) || !hex.StartsWith("#") || hex.Length != 7)
                return false;

            return hex.Skip(1).All(c => "0123456789ABCDEFabcdef".Contains(c));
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
