using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;
using System.IO;
using Microsoft.Win32;
using System.Text.RegularExpressions;
using System.Globalization;
using Tesseract;

namespace DataManagement.Desktop.Views
{
    public partial class AddReceiptWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly int _userId;
        private List<StoreDto> _stores = new();
        private List<CreateReceiptItemDto> _receiptItems = new();
        private string? _selectedImagePath;
        private byte[]? _imageData;
        private HashSet<int> _selectedTagIds = new();

        public AddReceiptWindow(int userId)
        {
            InitializeComponent();
            
            _userId = userId;
            
            // Get base URL from configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .Build();
            
            var baseUrl = configuration.GetValue<string>("ApiSettings:BaseUrl") ?? "http://localhost:5094";
            
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseUrl + "/");
            
            // Set default values
            PurchaseDatePicker.SelectedDate = DateTime.Today;
            PaymentMethodComboBox.SelectedIndex = 0; // Default to Cash
            
            LoadStoresAsync();
            LoadTagsAsync();
            SetupEventHandlers();
        }

        private async void LoadStoresAsync()
        {
            try
            {
                var stores = await _httpClient.GetFromJsonAsync<List<StoreDto>>("api/stores");
                if (stores != null)
                {
                    _stores = stores;
                    StoreComboBox.ItemsSource = stores;
                    if (stores.Any())
                        StoreComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading stores: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void LoadTagsAsync()
        {
            try
            {
                var tags = await _httpClient.GetFromJsonAsync<List<TagDto>>("api/tags");
                if (tags != null)
                {
                    TagsComboBox.ItemsSource = tags;
                    // Set initial display text
                    UpdateTagsDisplayText();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tags: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SetupEventHandlers()
        {
            // Auto-calculate total when individual amounts change
            SubtotalTextBox.TextChanged += CalculateTotal;
            TaxTextBox.TextChanged += CalculateTotal;
            DiscountTextBox.TextChanged += CalculateTotal;
            TipTextBox.TextChanged += CalculateTotal;
        }

        private void CalculateTotal(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            try
            {
                decimal subtotal = ParseDecimal(SubtotalTextBox.Text);
                decimal tax = ParseDecimal(TaxTextBox.Text);
                decimal discount = ParseDecimal(DiscountTextBox.Text);
                decimal tip = ParseDecimal(TipTextBox.Text);

                decimal total = subtotal + tax - discount + tip;
                TotalAmountTextBox.Text = total.ToString("F2");
            }
            catch
            {
                // Ignore calculation errors during typing
            }
        }

        private decimal ParseDecimal(string text)
        {
            return decimal.TryParse(text, out decimal result) ? result : 0;
        }

        private async void SaveReceipt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate required fields
                if (PurchaseDatePicker.SelectedDate == null)
                {
                    MessageBox.Show("Please select a purchase date.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(TotalAmountTextBox.Text) || 
                    !decimal.TryParse(TotalAmountTextBox.Text, out decimal totalAmount) || 
                    totalAmount <= 0)
                {
                    MessageBox.Show("Please enter a valid total amount.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (PaymentMethodComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Please select a payment method.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Get selected tag IDs from the HashSet
                var selectedTagIds = _selectedTagIds.ToList();
                
                // Debug: Show selected tags
                System.Diagnostics.Debug.WriteLine($"Selected Tag Count: {selectedTagIds.Count}");
                System.Diagnostics.Debug.WriteLine($"Selected Tag IDs: {string.Join(", ", selectedTagIds)}");

                // Create receipt DTO
                var createReceiptDto = new CreateReceiptDto
                {
                    UserId = _userId,  // Use the logged-in user ID
                    StoreId = StoreComboBox.SelectedValue as int?,
                    PurchaseDate = PurchaseDatePicker.SelectedDate.Value,
                    TotalAmount = totalAmount,
                    SubtotalAmount = ParseDecimal(SubtotalTextBox.Text),
                    TaxAmount = ParseDecimal(TaxTextBox.Text),
                    DiscountAmount = ParseDecimal(DiscountTextBox.Text),
                    TipAmount = ParseDecimal(TipTextBox.Text),
                    PaymentMethod = ((System.Windows.Controls.ComboBoxItem)PaymentMethodComboBox.SelectedItem).Tag?.ToString() ?? "CASH",
                    ReceiptNumber = string.IsNullOrWhiteSpace(ReceiptNumberTextBox.Text) ? null : ReceiptNumberTextBox.Text,
                    CashierName = string.IsNullOrWhiteSpace(CashierNameTextBox.Text) ? null : CashierNameTextBox.Text,
                    Notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text,
                    IsReturn = false,
                    Items = _receiptItems,  // Include the items list
                    TagIds = selectedTagIds,  // Include selected tags
                    ImageData = _imageData,  // Include the uploaded image
                    ImageFileName = _selectedImagePath != null ? Path.GetFileName(_selectedImagePath) : null
                };

                // Send to API
                var response = await _httpClient.PostAsJsonAsync("api/receipts", createReceiptDto);
                
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Receipt saved successfully!", "Success", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error saving receipt ({response.StatusCode}):\n{errorContent}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException != null ? $"\nInner: {ex.InnerException.Message}" : "";
                MessageBox.Show($"Error saving receipt:\n{ex.Message}{innerMessage}\n\nStack: {ex.StackTrace}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddReceiptItemDialog();
            if (dialog.ShowDialog() == true && dialog.ReceiptItem != null)
            {
                _receiptItems.Add(dialog.ReceiptItem);
                RefreshItemsList();
                UpdateItemsTotal();
            }
        }

        private void EditItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CreateReceiptItemDto item)
            {
                var index = _receiptItems.IndexOf(item);
                if (index >= 0)
                {
                    var dialog = new AddReceiptItemDialog(item);
                    if (dialog.ShowDialog() == true && dialog.ReceiptItem != null)
                    {
                        _receiptItems[index] = dialog.ReceiptItem;
                        RefreshItemsList();
                        UpdateItemsTotal();
                    }
                }
            }
        }

        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CreateReceiptItemDto item)
            {
                var result = MessageBox.Show($"Remove '{item.ItemName}' from receipt?", "Confirm Delete", 
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    _receiptItems.Remove(item);
                    RefreshItemsList();
                    UpdateItemsTotal();
                }
            }
        }

        private void RefreshItemsList()
        {
            ItemsListBox.ItemsSource = null;
            ItemsListBox.ItemsSource = _receiptItems;
        }

        private void UpdateItemsTotal()
        {
            decimal total = _receiptItems.Sum(item => item.TotalPrice);
            ItemsTotalTextBlock.Text = $"Items Total: {total:C2}";
            
            // Auto-update subtotal if it matches items total
            if (_receiptItems.Any())
            {
                SubtotalTextBox.Text = total.ToString("F2");
            }
        }

        private void UploadImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select Receipt Image",
                Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All files (*.*)|*.*",
                FilterIndex = 1
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _selectedImagePath = openFileDialog.FileName;
                    _imageData = File.ReadAllBytes(_selectedImagePath);

                    // Load and display the image
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(_selectedImagePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    ReceiptImagePreview.Source = bitmap;
                    ReceiptImagePreview.Visibility = Visibility.Visible;
                    ImagePlaceholder.Visibility = Visibility.Collapsed;

                    // Update status
                    ImageStatusTextBlock.Text = $"Image uploaded: {Path.GetFileName(_selectedImagePath)}";
                    ImageStatusTextBlock.FontStyle = FontStyles.Normal;

                    // Enable scan button
                    ScanImageButton.IsEnabled = true;
                    ScanStatusTextBlock.Text = "Click 'Scan Image' to extract receipt data";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void ScanImage_Click(object sender, RoutedEventArgs e)
        {
            if (_imageData == null || string.IsNullOrEmpty(_selectedImagePath))
            {
                MessageBox.Show("Please upload an image first.", "No Image", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                LoadingPanel.Visibility = Visibility.Visible;
                LoadingTextBlock.Text = "Scanning receipt image...";

                // Simulate OCR scanning (in a real implementation, you would use Tesseract or Azure Computer Vision)
                await Task.Delay(1500); // Simulate processing time

                // Extract text from image using simple pattern matching
                // In a production environment, you would use OCR library like:
                // - Tesseract OCR
                // - Azure Computer Vision
                // - Google Cloud Vision API
                var extractedData = await SimulateOCRExtraction(_selectedImagePath);

                // Populate form fields with extracted data
                if (extractedData.ContainsKey("store") && !string.IsNullOrEmpty(extractedData["store"]))
                {
                    var extractedStoreName = extractedData["store"];
                    
                    // Try to match existing store name
                    var matchedStore = _stores.FirstOrDefault(s => 
                        s.StoreName.Contains(extractedStoreName, StringComparison.OrdinalIgnoreCase) ||
                        extractedStoreName.Contains(s.StoreName, StringComparison.OrdinalIgnoreCase));
                    
                    if (matchedStore != null)
                    {
                        StoreComboBox.SelectedValue = matchedStore.StoreId;
                    }
                    else
                    {
                        // Store doesn't exist - create it
                        await CreateAndSelectStore(extractedStoreName);
                    }
                }

                if (extractedData.ContainsKey("receiptNumber"))
                {
                    ReceiptNumberTextBox.Text = extractedData["receiptNumber"];
                }

                if (extractedData.ContainsKey("date") && DateTime.TryParse(extractedData["date"], out DateTime purchaseDate))
                {
                    PurchaseDatePicker.SelectedDate = purchaseDate;
                }

                if (extractedData.ContainsKey("subtotal") && decimal.TryParse(extractedData["subtotal"], out decimal subtotal))
                {
                    SubtotalTextBox.Text = subtotal.ToString("F2");
                }

                if (extractedData.ContainsKey("tax") && decimal.TryParse(extractedData["tax"], out decimal tax))
                {
                    TaxTextBox.Text = tax.ToString("F2");
                }

                if (extractedData.ContainsKey("total") && decimal.TryParse(extractedData["total"], out decimal total))
                {
                    TotalAmountTextBox.Text = total.ToString("F2");
                }

                if (extractedData.ContainsKey("paymentMethod"))
                {
                    var paymentMethod = extractedData["paymentMethod"];
                    foreach (ComboBoxItem item in PaymentMethodComboBox.Items)
                    {
                        // Check both Tag and Content for matching
                        if ((item.Tag?.ToString().Contains(paymentMethod, StringComparison.OrdinalIgnoreCase) ?? false) ||
                            (item.Content.ToString()?.Contains(paymentMethod, StringComparison.OrdinalIgnoreCase) ?? false))
                        {
                            PaymentMethodComboBox.SelectedItem = item;
                            break;
                        }
                    }
                }

                LoadingPanel.Visibility = Visibility.Collapsed;
                ScanStatusTextBlock.Text = "✓ Receipt scanned successfully! Review and edit fields as needed.";
                ScanStatusTextBlock.Foreground = System.Windows.Media.Brushes.Green;

                MessageBox.Show("Receipt data extracted successfully!\n\nPlease review and correct any fields as needed.", 
                    "Scan Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                LoadingPanel.Visibility = Visibility.Collapsed;
                ScanStatusTextBlock.Text = $"⚠ Error scanning image: {ex.Message}";
                ScanStatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                
                MessageBox.Show($"Error scanning receipt: {ex.Message}", "Scan Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<Dictionary<string, string>> SimulateOCRExtraction(string imagePath)
        {
            var result = new Dictionary<string, string>();

            await Task.Run(() =>
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"[OCR] Starting Tesseract extraction for: {imagePath}");
                    
                    // Path to tessdata directory
                    string tessdataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");
                    
                    if (!Directory.Exists(tessdataPath))
                    {
                        System.Diagnostics.Debug.WriteLine($"[OCR] ERROR: tessdata directory not found at: {tessdataPath}");
                        throw new DirectoryNotFoundException($"tessdata directory not found. Expected at: {tessdataPath}");
                    }

                    // Initialize Tesseract engine
                    using var engine = new TesseractEngine(tessdataPath, "eng", EngineMode.Default);
                    using var img = Pix.LoadFromFile(imagePath);
                    using var page = engine.Process(img);
                    
                    string extractedText = page.GetText();
                    System.Diagnostics.Debug.WriteLine($"[OCR] Extracted text length: {extractedText.Length} characters");
                    System.Diagnostics.Debug.WriteLine($"[OCR] Raw text:\n{extractedText}");
                    
                    // Parse the extracted text for receipt information
                    result = ParseReceiptText(extractedText);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[OCR] Exception: {ex.Message}");
                    MessageBox.Show($"OCR extraction failed: {ex.Message}\n\nPlease ensure tessdata folder exists with eng.traineddata file.", 
                        "OCR Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    
                    // Fallback to empty result
                    result["store"] = "";
                    result["receiptNumber"] = "";
                    result["date"] = DateTime.Now.ToString("yyyy-MM-dd");
                    result["subtotal"] = "0.00";
                    result["tax"] = "0.00";
                    result["total"] = "0.00";
                    result["paymentMethod"] = "";
                }
            });

            return result;
        }

        private Dictionary<string, string> ParseReceiptText(string text)
        {
            var result = new Dictionary<string, string>();
            
            // Normalize text
            text = text.ToUpper();
            var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            
            System.Diagnostics.Debug.WriteLine($"[OCR-Parse] Processing {lines.Length} lines");
            
            // Initialize defaults
            string store = "";
            string receiptNumber = "";
            string date = "";
            decimal subtotal = 0m;
            decimal tax = 0m;
            decimal total = 0m;
            string paymentMethod = "";
            
            // Common store name patterns
            var storePatterns = new[]
            {
                "COSTCO",
                "WALMART",
                "TARGET",
                "SAFEWAY",
                "KROGER",
                "CVS",
                "WALGREENS",
                "HOME DEPOT",
                "LOWE",
                "BEST BUY",
                "WHOLE FOODS",
                "TRADER JOE"
            };
            
            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();
                
                // Try to find store name (usually in first few lines)
                if (string.IsNullOrEmpty(store))
                {
                    foreach (var pattern in storePatterns)
                    {
                        if (trimmedLine.Contains(pattern))
                        {
                            store = pattern;
                            System.Diagnostics.Debug.WriteLine($"[OCR-Parse] Found store: {store}");
                            break;
                        }
                    }
                }
                
                // Look for total pattern: "TOTAL" followed by amount
                // Pattern: TOTAL $123.45 or TOTAL: $123.45 or TOTAL 123.45
                var totalMatch = Regex.Match(trimmedLine, @"TOTAL\s*:?\s*\$?\s*([\d,]+\.?\d*)");
                if (totalMatch.Success && total == 0m)
                {
                    if (decimal.TryParse(totalMatch.Groups[1].Value.Replace(",", ""), out decimal parsedTotal))
                    {
                        total = parsedTotal;
                        System.Diagnostics.Debug.WriteLine($"[OCR-Parse] Found total: {total:F2}");
                    }
                }
                
                // Look for tax pattern
                var taxMatch = Regex.Match(trimmedLine, @"TAX\s*:?\s*\$?\s*([\d,]+\.?\d*)");
                if (taxMatch.Success && tax == 0m)
                {
                    if (decimal.TryParse(taxMatch.Groups[1].Value.Replace(",", ""), out decimal parsedTax))
                    {
                        tax = parsedTax;
                        System.Diagnostics.Debug.WriteLine($"[OCR-Parse] Found tax: {tax:F2}");
                    }
                }
                
                // Look for subtotal pattern
                var subtotalMatch = Regex.Match(trimmedLine, @"SUB\s*TOTAL\s*:?\s*\$?\s*([\d,]+\.?\d*)");
                if (subtotalMatch.Success && subtotal == 0m)
                {
                    if (decimal.TryParse(subtotalMatch.Groups[1].Value.Replace(",", ""), out decimal parsedSubtotal))
                    {
                        subtotal = parsedSubtotal;
                        System.Diagnostics.Debug.WriteLine($"[OCR-Parse] Found subtotal: {subtotal:F2}");
                    }
                }
                
                // Look for date patterns (MM/DD/YYYY or similar)
                if (string.IsNullOrEmpty(date))
                {
                    var dateMatch = Regex.Match(trimmedLine, @"(\d{1,2}[\/\-]\d{1,2}[\/\-]\d{2,4})");
                    if (dateMatch.Success)
                    {
                        try
                        {
                            DateTime parsedDate = DateTime.Parse(dateMatch.Groups[1].Value);
                            date = parsedDate.ToString("yyyy-MM-dd");
                            System.Diagnostics.Debug.WriteLine($"[OCR-Parse] Found date: {date}");
                        }
                        catch { /* Invalid date format */ }
                    }
                }
                
                // Look for payment method
                if (string.IsNullOrEmpty(paymentMethod))
                {
                    if (trimmedLine.Contains("VISA")) paymentMethod = "Credit Card";
                    else if (trimmedLine.Contains("MASTERCARD")) paymentMethod = "Credit Card";
                    else if (trimmedLine.Contains("AMEX") || trimmedLine.Contains("AMERICAN EXPRESS")) paymentMethod = "Credit Card";
                    else if (trimmedLine.Contains("DEBIT")) paymentMethod = "Debit Card";
                    else if (trimmedLine.Contains("CASH")) paymentMethod = "Cash";
                    
                    if (!string.IsNullOrEmpty(paymentMethod))
                    {
                        System.Diagnostics.Debug.WriteLine($"[OCR-Parse] Found payment method: {paymentMethod}");
                    }
                }
                
                // Look for receipt number patterns
                if (string.IsNullOrEmpty(receiptNumber))
                {
                    var receiptMatch = Regex.Match(trimmedLine, @"(RECEIPT|RCP|#|NO\.?)\s*:?\s*([A-Z0-9\-]+)");
                    if (receiptMatch.Success && receiptMatch.Groups[2].Value.Length >= 3)
                    {
                        receiptNumber = receiptMatch.Groups[2].Value;
                        System.Diagnostics.Debug.WriteLine($"[OCR-Parse] Found receipt#: {receiptNumber}");
                    }
                }
            }
            
            // Calculate subtotal if not found but we have total and tax
            if (subtotal == 0m && total > 0m && tax > 0m)
            {
                subtotal = total - tax;
                System.Diagnostics.Debug.WriteLine($"[OCR-Parse] Calculated subtotal: {subtotal:F2}");
            }
            
            // Build result
            result["store"] = string.IsNullOrEmpty(store) ? "Unknown Store" : store;
            result["receiptNumber"] = receiptNumber;
            result["date"] = string.IsNullOrEmpty(date) ? DateTime.Now.ToString("yyyy-MM-dd") : date;
            result["subtotal"] = subtotal.ToString("F2");
            result["tax"] = tax.ToString("F2");
            result["total"] = total.ToString("F2");
            result["paymentMethod"] = string.IsNullOrEmpty(paymentMethod) ? "Cash" : paymentMethod;
            
            System.Diagnostics.Debug.WriteLine($"[OCR-Parse] Final result: Store={result["store"]}, Total={result["total"]}, Tax={result["tax"]}");
            
            return result;
        }

        private void TagsComboBox_DropDownOpened(object sender, EventArgs e)
        {
            // Update checkbox states based on selected tags
            if (sender is ComboBox comboBox)
            {
                comboBox.StaysOpenOnEdit = true;
                
                // Update all checkboxes to match selected state
                foreach (var item in comboBox.Items)
                {
                    if (item is TagDto tag)
                    {
                        var container = comboBox.ItemContainerGenerator.ContainerFromItem(item) as System.Windows.Controls.ComboBoxItem;
                        if (container != null)
                        {
                            var checkBox = FindVisualChild<CheckBox>(container);
                            if (checkBox != null)
                            {
                                // Temporarily remove event handlers to avoid triggering during initialization
                                checkBox.Checked -= TagCheckBox_Changed;
                                checkBox.Unchecked -= TagCheckBox_Changed;
                                
                                checkBox.IsChecked = _selectedTagIds.Contains(tag.TagId);
                                
                                // Re-add event handlers
                                checkBox.Checked += TagCheckBox_Changed;
                                checkBox.Unchecked += TagCheckBox_Changed;
                            }
                        }
                    }
                }
            }
        }

        private T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typedChild)
                    return typedChild;
                
                var result = FindVisualChild<T>(child);
                if (result != null)
                    return result;
            }
            return null;
        }

        private void TagsComboBox_DropDownClosed(object sender, EventArgs e)
        {
            UpdateTagsDisplayText();
        }

        private void TagCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.DataContext is TagDto tag)
            {
                System.Diagnostics.Debug.WriteLine($"Tag checkbox changed: {tag.TagName} (ID: {tag.TagId}), Checked: {checkBox.IsChecked}");
                
                if (checkBox.IsChecked == true)
                {
                    _selectedTagIds.Add(tag.TagId);
                    System.Diagnostics.Debug.WriteLine($"Added tag {tag.TagId}. Total selected: {_selectedTagIds.Count}");
                }
                else
                {
                    _selectedTagIds.Remove(tag.TagId);
                    System.Diagnostics.Debug.WriteLine($"Removed tag {tag.TagId}. Total selected: {_selectedTagIds.Count}");
                }
                UpdateTagsDisplayText();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"Tag checkbox event failed - Sender type: {sender?.GetType().Name}, DataContext type: {(sender as CheckBox)?.DataContext?.GetType().Name}");
            }
        }

        private async Task CreateAndSelectStore(string storeName)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[CreateStore] Creating new store: {storeName}");
                
                // Create new store DTO - use null for optional fields to avoid validation errors
                var newStore = new
                {
                    StoreName = storeName,
                    StoreAddress = "Auto-created from receipt scan",
                    City = (string?)null,
                    State = (string?)null,
                    ZipCode = (string?)null,
                    Country = "USA",
                    PhoneNumber = (string?)null,  // null instead of empty string to avoid Phone validation
                    Email = (string?)null,
                    Website = (string?)null,      // null instead of empty string to avoid Url validation
                    StoreType = "Retail"
                };

                // Send POST request to create store
                var response = await _httpClient.PostAsJsonAsync("api/stores", newStore);
                
                if (response.IsSuccessStatusCode)
                {
                    var createdStore = await response.Content.ReadFromJsonAsync<StoreDto>();
                    
                    if (createdStore != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"[CreateStore] Store created with ID: {createdStore.StoreId}, Name: {createdStore.StoreName}");
                        
                        // Reload all stores to ensure we have the latest data
                        var allStores = await _httpClient.GetFromJsonAsync<List<StoreDto>>("api/stores");
                        if (allStores != null)
                        {
                            _stores = allStores;
                            StoreComboBox.ItemsSource = null; // Clear binding
                            StoreComboBox.ItemsSource = _stores; // Rebind with updated list
                            
                            // Select the newly created store
                            StoreComboBox.SelectedValue = createdStore.StoreId;
                            
                            System.Diagnostics.Debug.WriteLine($"[CreateStore] Store list reloaded. Total stores: {_stores.Count}. Selected StoreId: {StoreComboBox.SelectedValue}");
                            
                            MessageBox.Show($"New store '{storeName}' was automatically created and selected.", 
                                "Store Created", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"[CreateStore] Failed. Status: {response.StatusCode}, Error: {errorContent}");
                    MessageBox.Show($"Could not automatically create store '{storeName}'.\nError: {errorContent}\n\nPlease select a store manually.", 
                        "Store Creation Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CreateStore] Exception: {ex.Message}\nStack: {ex.StackTrace}");
                MessageBox.Show($"Error creating store: {ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateTagsDisplayText()
        {
            if (TagsComboBox.ItemsSource is List<TagDto> tags && _selectedTagIds.Any())
            {
                var selectedTagNames = tags
                    .Where(t => _selectedTagIds.Contains(t.TagId))
                    .Select(t => t.TagName);
                TagsComboBox.Text = string.Join(", ", selectedTagNames);
            }
            else
            {
                TagsComboBox.Text = "Select tags...";
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _httpClient?.Dispose();
            base.OnClosed(e);
        }
    }
}