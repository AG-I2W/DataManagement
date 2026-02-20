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
    public partial class AddTagWindow : Window
    {
        private readonly HttpClient _httpClient;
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

        public AddTagWindow()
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
            TagColorComboBox.SelectedIndex = 0; // Default to Blue
            TagTypeComboBox.SelectedIndex = 0; // Default to CUSTOM
            
            // Setup event handlers
            TagColorComboBox.SelectionChanged += TagColorComboBox_SelectionChanged;
            CustomColorTextBox.TextChanged += CustomColorTextBox_TextChanged;
            
            UpdateColorPreview();
        }

        private void TagColorComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (TagColorComboBox.SelectedItem != null)
            {
                var selectedColor = ((System.Windows.Controls.ComboBoxItem)TagColorComboBox.SelectedItem).Content.ToString();
                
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

        private void CustomColorTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (TagColorComboBox.SelectedItem != null)
            {
                var selectedColor = ((System.Windows.Controls.ComboBoxItem)TagColorComboBox.SelectedItem).Content.ToString();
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
                    var selectedColor = ((System.Windows.Controls.ComboBoxItem)TagColorComboBox.SelectedItem).Content.ToString();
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

        private async void SaveTag_Click(object sender, RoutedEventArgs e)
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
                    var selectedColor = ((System.Windows.Controls.ComboBoxItem)TagColorComboBox.SelectedItem).Content.ToString();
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

                // Create tag DTO
                var app = Application.Current as App;
                var currentUser = app?.AuthenticationService?.CurrentUser;
                
                if (currentUser == null)
                {
                    MessageBox.Show("You must be logged in to add tags.", "Authentication Required", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var createTagDto = new CreateTagDto
                {
                    TagName = TagNameTextBox.Text.Trim(),
                    Color = colorValue,
                    Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ? null : DescriptionTextBox.Text.Trim(),
                    TagType = TagTypeComboBox.SelectedItem != null ? 
                        ((System.Windows.Controls.ComboBoxItem)TagTypeComboBox.SelectedItem).Content.ToString() : "CUSTOM",
                    IsGlobal = IsGlobalCheckBox.IsChecked ?? false,
                    CreatedBy = currentUser.UserId // Use logged-in user ID
                };

                // Send to API
                var response = await _httpClient.PostAsJsonAsync("api/tags", createTagDto);
                
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tag saved successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error saving tag: {errorContent}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving tag: {ex.Message}", "Error", 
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