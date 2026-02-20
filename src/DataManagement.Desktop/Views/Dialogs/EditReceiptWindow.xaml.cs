using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Win32;
using System.Text.RegularExpressions;
using Tesseract;

namespace DataManagement.Desktop.Views
{
    public partial class EditReceiptWindow : Window, INotifyPropertyChanged
    {
        private readonly HttpClient _httpClient;
        private readonly int _receiptId;
        private ReceiptDto? _currentReceipt;
        private bool _isLoading = true;
        private bool _isDataLoaded = false;
        private byte[]? _imageData;
        private string? _selectedImagePath;
        private HashSet<int> _selectedTagIds = new();
        private ObservableCollection<ReceiptItemDto> _receiptItems = new();

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public bool IsDataLoaded
        {
            get => _isDataLoaded;
            set
            {
                _isDataLoaded = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public EditReceiptWindow(int receiptId)
        {
            InitializeComponent();
            DataContext = this;
            _receiptId = receiptId;

            // Get base URL from configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .Build();

            var baseUrl = configuration.GetValue<string>("ApiSettings:BaseUrl") ?? "http://localhost:5094";

            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseUrl + "/");

            Loaded += EditReceiptWindow_Loaded;
        }

        private async void EditReceiptWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadStoresAsync();
            await LoadTagsAsync();
            await LoadReceiptDataAsync();
        }

        private async System.Threading.Tasks.Task LoadStoresAsync()
        {
            try
            {
                var stores = await _httpClient.GetFromJsonAsync<List<StoreDto>>("api/stores");
                if (stores != null)
                {
                    StoreComboBox.ItemsSource = stores;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading stores: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task LoadTagsAsync()
        {
            try
            {
                var tags = await _httpClient.GetFromJsonAsync<List<TagDto>>("api/tags");
                if (tags != null)
                {
                    TagsComboBox.ItemsSource = tags;
                    UpdateTagsDisplayText();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading tags: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task LoadReceiptDataAsync()
        {
            try
            {
                IsLoading = true;
                IsDataLoaded = false;

                _currentReceipt = await _httpClient.GetFromJsonAsync<ReceiptDto>($"api/receipts/{_receiptId}");

                if (_currentReceipt != null)
                {
                    // Populate form fields
                    if (_currentReceipt.StoreId.HasValue)
                    {
                        StoreComboBox.SelectedValue = _currentReceipt.StoreId.Value;
                    }

                    PurchaseDatePicker.SelectedDate = _currentReceipt.PurchaseDate;
                    TotalAmountTextBox.Text = _currentReceipt.TotalAmount.ToString("F2");
                    SubtotalAmountTextBox.Text = _currentReceipt.SubtotalAmount.ToString("F2");
                    TaxAmountTextBox.Text = _currentReceipt.TaxAmount.ToString("F2");
                    DiscountAmountTextBox.Text = _currentReceipt.DiscountAmount.ToString("F2");

                    // Set Payment Method
                    foreach (ComboBoxItem item in PaymentMethodComboBox.Items)
                    {
                        if (item.Tag?.ToString() == _currentReceipt.PaymentMethod)
                        {
                            PaymentMethodComboBox.SelectedItem = item;
                            break;
                        }
                    }

                    ReceiptNumberTextBox.Text = _currentReceipt.ReceiptNumber ?? string.Empty;
                    CashierNameTextBox.Text = _currentReceipt.CashierName ?? string.Empty;
                    NotesTextBox.Text = _currentReceipt.Notes ?? string.Empty;

                    // Set Status
                    foreach (ComboBoxItem item in StatusComboBox.Items)
                    {
                        if (item.Tag?.ToString() == _currentReceipt.ReceiptStatus)
                        {
                            StatusComboBox.SelectedItem = item;
                            break;
                        }
                    }

                    IsReturnCheckBox.IsChecked = _currentReceipt.IsReturn;

                    // Load image if exists
                    if (_currentReceipt.ImageData != null && _currentReceipt.ImageData.Length > 0)
                    {
                        _imageData = _currentReceipt.ImageData;
                        DisplayImage(_imageData);
                    }

                    // Select existing tags
                    if (_currentReceipt.Tags != null && _currentReceipt.Tags.Any())
                    {
                        foreach (var tag in _currentReceipt.Tags)
                        {
                            _selectedTagIds.Add(tag.TagId);
                        }
                        UpdateTagCheckboxes();
                        UpdateTagsDisplayText();
                    }

                    // Load items if available
                    if (_currentReceipt.Items != null && _currentReceipt.Items.Any())
                    {
                        _receiptItems.Clear();
                        foreach (var item in _currentReceipt.Items)
                        {
                            _receiptItems.Add(item);
                        }
                        RefreshItemsList();
                        System.Diagnostics.Debug.WriteLine($"[EditReceipt] Loaded {_currentReceipt.Items.Count} items for receipt {_receiptId}");
                    }
                    else
                    {
                        _receiptItems.Clear();
                        RefreshItemsList();
                        System.Diagnostics.Debug.WriteLine($"[EditReceipt] No items found for receipt {_receiptId}");
                    }

                    IsDataLoaded = true;
                }
                else
                {
                    MessageBox.Show("Receipt not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading receipt: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate inputs
                if (!PurchaseDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Please select a purchase date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(TotalAmountTextBox.Text, out decimal totalAmount) || totalAmount <= 0)
                {
                    MessageBox.Show("Please enter a valid total amount.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (PaymentMethodComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Please select a payment method.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                decimal.TryParse(SubtotalAmountTextBox.Text, out decimal subtotalAmount);
                decimal.TryParse(TaxAmountTextBox.Text, out decimal taxAmount);
                decimal.TryParse(DiscountAmountTextBox.Text, out decimal discountAmount);

                // Get selected tag IDs from the HashSet
                var selectedTagIds = _selectedTagIds.ToList();
                
                System.Diagnostics.Debug.WriteLine($"[EditReceipt] Selected Tag Count: {selectedTagIds.Count}");
                System.Diagnostics.Debug.WriteLine($"[EditReceipt] Selected Tag IDs: {string.Join(", ", selectedTagIds)}");

                // Convert receipt items to UpdateReceiptItemDto
                System.Diagnostics.Debug.WriteLine($"[EditReceipt] ===== ITEM CONVERSION DEBUG =====");
                System.Diagnostics.Debug.WriteLine($"[EditReceipt] Items count in _receiptItems: {_receiptItems.Count}");
                foreach (var sourceItem in _receiptItems)
                {
                    System.Diagnostics.Debug.WriteLine($"[EditReceipt] SOURCE ITEM: Name='{sourceItem.ItemName}', ItemId={sourceItem.ItemId}, ProductId={sourceItem.ProductId}, Qty={sourceItem.Quantity}, Price={sourceItem.UnitPrice}");
                }
                
                var items = _receiptItems.Select(item => new UpdateReceiptItemDto
                {
                    ItemId = item.ItemId > 0 ? item.ItemId : (int?)null,
                    ProductId = item.ProductId,
                    ItemName = item.ItemName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice,
                    DiscountAmount = item.DiscountAmount,
                    TaxAmount = item.TaxAmount,
                    TaxRate = item.TaxRate,
                    ItemNotes = item.ItemNotes,
                    LineNumber = item.LineNumber,
                    IsReturnItem = item.IsReturnItem
                }).ToList();

                System.Diagnostics.Debug.WriteLine($"[EditReceipt] ===== CONVERTED DTO ITEMS =====");
                System.Diagnostics.Debug.WriteLine($"[EditReceipt] Items to send: {items.Count}");
                foreach (var item in items)
                {
                    System.Diagnostics.Debug.WriteLine($"[EditReceipt] DTO ITEM: Name='{item.ItemName}', ItemId={item.ItemId}, ProductId={item.ProductId}, Qty={item.Quantity}, Price={item.UnitPrice}");
                }

                // Create update DTO
                var updateDto = new UpdateReceiptDto
                {
                    StoreId = (int?)StoreComboBox.SelectedValue,
                    PurchaseDate = PurchaseDatePicker.SelectedDate.Value,
                    TotalAmount = totalAmount,
                    SubtotalAmount = subtotalAmount,
                    TaxAmount = taxAmount,
                    DiscountAmount = discountAmount,
                    TipAmount = 0, // You can add a field for this if needed
                    PaymentMethod = ((ComboBoxItem)PaymentMethodComboBox.SelectedItem).Tag?.ToString(),
                    ReceiptNumber = string.IsNullOrWhiteSpace(ReceiptNumberTextBox.Text) ? null : ReceiptNumberTextBox.Text,
                    CashierName = string.IsNullOrWhiteSpace(CashierNameTextBox.Text) ? null : CashierNameTextBox.Text,
                    Notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text,
                    ReceiptStatus = (StatusComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString(),
                    IsReturn = IsReturnCheckBox.IsChecked ?? false,
                    Items = items,  // Include edited items
                    TagIds = selectedTagIds,  // Include selected tags
                    ImageData = _imageData,
                    ImageFileName = _selectedImagePath != null ? Path.GetFileName(_selectedImagePath) : null
                };

                IsLoading = true;
                
                System.Diagnostics.Debug.WriteLine($"[EditReceipt] Sending update request for Receipt ID: {_receiptId}");
                System.Diagnostics.Debug.WriteLine($"[EditReceipt] Update DTO: StoreId={updateDto.StoreId}, TagIds={string.Join(",", updateDto.TagIds ?? new List<int>())}");
                
                var response = await _httpClient.PutAsJsonAsync($"api/receipts/{_receiptId}", updateDto);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Receipt updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"[EditReceipt] API Error: StatusCode={response.StatusCode}, Content={errorContent}");
                    MessageBox.Show($"Failed to update receipt.\n\nStatus: {response.StatusCode}\n\nDetails: {errorContent}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating receipt: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Image handling methods
        private void UploadImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Title = "Select Receipt Image"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _selectedImagePath = openFileDialog.FileName;
                    _imageData = File.ReadAllBytes(_selectedImagePath);
                    DisplayImage(_imageData);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DisplayImage(byte[]? imageData)
        {
            if (imageData == null || imageData.Length == 0)
            {
                ReceiptImagePreview.Visibility = Visibility.Collapsed;
                NoImageText.Visibility = Visibility.Visible;
                ScanImageButton.IsEnabled = false;
                ClearImageButton.IsEnabled = false;
                return;
            }

            try
            {
                using var ms = new MemoryStream(imageData);
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = ms;
                bitmap.EndInit();
                bitmap.Freeze();

                ReceiptImagePreview.Source = bitmap;
                ReceiptImagePreview.Visibility = Visibility.Visible;
                NoImageText.Visibility = Visibility.Collapsed;
                ScanImageButton.IsEnabled = true;
                ClearImageButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ScanImage_Click(object sender, RoutedEventArgs e)
        {
            if (_imageData == null)
            {
                MessageBox.Show("Please upload an image first.", "No Image", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Simulate OCR scanning with a progress indicator
                IsLoading = true;
                await System.Threading.Tasks.Task.Delay(1500); // Simulate processing time

                // Simulated OCR results
                var ocrResults = SimulateOCRExtraction();

                // Handle store name - match or create
                if (!string.IsNullOrWhiteSpace(ocrResults.StoreName))
                {
                    await HandleStoreSelection(ocrResults.StoreName);
                }

                // Fill form fields with extracted data
                if (!string.IsNullOrWhiteSpace(ocrResults.ReceiptNumber))
                    ReceiptNumberTextBox.Text = ocrResults.ReceiptNumber;

                if (ocrResults.TotalAmount > 0)
                    TotalAmountTextBox.Text = ocrResults.TotalAmount.ToString("F2");

                if (ocrResults.SubtotalAmount > 0)
                    SubtotalAmountTextBox.Text = ocrResults.SubtotalAmount.ToString("F2");

                if (ocrResults.TaxAmount > 0)
                    TaxAmountTextBox.Text = ocrResults.TaxAmount.ToString("F2");

                if (!string.IsNullOrWhiteSpace(ocrResults.CashierName))
                    CashierNameTextBox.Text = ocrResults.CashierName;

                if (ocrResults.PurchaseDate.HasValue)
                    PurchaseDatePicker.SelectedDate = ocrResults.PurchaseDate;

                MessageBox.Show("Image scanned successfully! Form fields have been updated.", "Scan Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error scanning image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ClearImage_Click(object sender, RoutedEventArgs e)
        {
            _imageData = null;
            _selectedImagePath = null;
            ReceiptImagePreview.Source = null;
            ReceiptImagePreview.Visibility = Visibility.Collapsed;
            NoImageText.Visibility = Visibility.Visible;
            ScanImageButton.IsEnabled = false;
            ClearImageButton.IsEnabled = false;
        }

        private async Task HandleStoreSelection(string storeName)
        {
            try
            {
                // First, load all stores
                var storesResponse = await _httpClient.GetAsync("api/stores");
                if (storesResponse.IsSuccessStatusCode)
                {
                    var stores = await storesResponse.Content.ReadFromJsonAsync<List<StoreDto>>();
                    
                    if (stores != null)
                    {
                        // Try to match existing store
                        var matchedStore = stores.FirstOrDefault(s =>
                            s.StoreName.Contains(storeName, StringComparison.OrdinalIgnoreCase) ||
                            storeName.Contains(s.StoreName, StringComparison.OrdinalIgnoreCase));
                        
                        if (matchedStore != null)
                        {
                            // Store exists - select it
                            StoreComboBox.SelectedValue = matchedStore.StoreId;
                            System.Diagnostics.Debug.WriteLine($"Matched existing store: {matchedStore.StoreName} (ID: {matchedStore.StoreId})");
                        }
                        else
                        {
                            // Store doesn't exist - create it
                            await CreateAndSelectStore(storeName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error handling store selection: {ex.Message}");
            }
        }

        private async Task CreateAndSelectStore(string storeName)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Creating new store: {storeName}");
                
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
                        // Reload stores and select the new one
                        await LoadStoresAsync();
                        StoreComboBox.SelectedValue = createdStore.StoreId;
                        
                        System.Diagnostics.Debug.WriteLine($"Store created successfully with ID: {createdStore.StoreId}");
                        MessageBox.Show($"New store '{storeName}' was automatically created.", 
                            "Store Created", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Failed to create store. Status: {response.StatusCode}, Error: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception creating store: {ex.Message}");
            }
        }

        private (string StoreName, string ReceiptNumber, decimal TotalAmount, decimal SubtotalAmount, decimal TaxAmount, string CashierName, DateTime? PurchaseDate) SimulateOCRExtraction()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[EditOCR] Starting Tesseract extraction for: {_selectedImagePath}");
                
                // Path to tessdata directory
                string tessdataPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");
                
                if (!Directory.Exists(tessdataPath))
                {
                    System.Diagnostics.Debug.WriteLine($"[EditOCR] ERROR: tessdata directory not found at: {tessdataPath}");
                    throw new DirectoryNotFoundException($"tessdata directory not found. Expected at: {tessdataPath}");
                }

                // Initialize Tesseract engine and extract text
                using var engine = new TesseractEngine(tessdataPath, "eng", EngineMode.Default);
                using var img = Pix.LoadFromFile(_selectedImagePath);
                using var page = engine.Process(img);
                
                string extractedText = page.GetText();
                System.Diagnostics.Debug.WriteLine($"[EditOCR] Extracted text length: {extractedText.Length} characters");
                
                // Parse the extracted text
                return ParseReceiptText(extractedText);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EditOCR] Exception: {ex.Message}");
                MessageBox.Show($"OCR extraction failed: {ex.Message}\n\nPlease ensure tessdata folder exists with eng.traineddata file.", 
                    "OCR Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                
                // Return empty defaults
                return (
                    StoreName: "",
                    ReceiptNumber: "",
                    TotalAmount: 0m,
                    SubtotalAmount: 0m,
                    TaxAmount: 0m,
                    CashierName: "",
                    PurchaseDate: null
                );
            }
        }

        private (string StoreName, string ReceiptNumber, decimal TotalAmount, decimal SubtotalAmount, decimal TaxAmount, string CashierName, DateTime? PurchaseDate) ParseReceiptText(string text)
        {
            // Normalize text
            text = text.ToUpper();
            var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            
            System.Diagnostics.Debug.WriteLine($"[EditOCR-Parse] Processing {lines.Length} lines");
            
            // Initialize defaults
            string store = "";
            string receiptNumber = "";
            DateTime? date = null;
            decimal subtotal = 0m;
            decimal tax = 0m;
            decimal total = 0m;
            string cashier = "";
            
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
                
                // Try to find store name
                if (string.IsNullOrEmpty(store))
                {
                    foreach (var pattern in storePatterns)
                    {
                        if (trimmedLine.Contains(pattern))
                        {
                            store = pattern;
                            System.Diagnostics.Debug.WriteLine($"[EditOCR-Parse] Found store: {store}");
                            break;
                        }
                    }
                }
                
                // Look for total
                var totalMatch = Regex.Match(trimmedLine, @"TOTAL\s*:?\s*\$?\s*([\d,]+\.?\d*)");
                if (totalMatch.Success && total == 0m)
                {
                    if (decimal.TryParse(totalMatch.Groups[1].Value.Replace(",", ""), out decimal parsedTotal))
                    {
                        total = parsedTotal;
                        System.Diagnostics.Debug.WriteLine($"[EditOCR-Parse] Found total: {total:F2}");
                    }
                }
                
                // Look for tax
                var taxMatch = Regex.Match(trimmedLine, @"TAX\s*:?\s*\$?\s*([\d,]+\.?\d*)");
                if (taxMatch.Success && tax == 0m)
                {
                    if (decimal.TryParse(taxMatch.Groups[1].Value.Replace(",", ""), out decimal parsedTax))
                    {
                        tax = parsedTax;
                        System.Diagnostics.Debug.WriteLine($"[EditOCR-Parse] Found tax: {tax:F2}");
                    }
                }
                
                // Look for subtotal
                var subtotalMatch = Regex.Match(trimmedLine, @"SUB\s*TOTAL\s*:?\s*\$?\s*([\d,]+\.?\d*)");
                if (subtotalMatch.Success && subtotal == 0m)
                {
                    if (decimal.TryParse(subtotalMatch.Groups[1].Value.Replace(",", ""), out decimal parsedSubtotal))
                    {
                        subtotal = parsedSubtotal;
                        System.Diagnostics.Debug.WriteLine($"[EditOCR-Parse] Found subtotal: {subtotal:F2}");
                    }
                }
                
                // Look for date
                if (!date.HasValue)
                {
                    var dateMatch = Regex.Match(trimmedLine, @"(\d{1,2}[\/\-]\d{1,2}[\/\-]\d{2,4})");
                    if (dateMatch.Success)
                    {
                        try
                        {
                            date = DateTime.Parse(dateMatch.Groups[1].Value);
                            System.Diagnostics.Debug.WriteLine($"[EditOCR-Parse] Found date: {date}");
                        }
                        catch { /* Invalid date format */ }
                    }
                }
                
                // Look for cashier
                if (string.IsNullOrEmpty(cashier))
                {
                    var cashierMatch = Regex.Match(trimmedLine, @"CASHIER\s*:?\s*([A-Z\s]+)");
                    if (cashierMatch.Success)
                    {
                        cashier = cashierMatch.Groups[1].Value.Trim();
                        System.Diagnostics.Debug.WriteLine($"[EditOCR-Parse] Found cashier: {cashier}");
                    }
                }
                
                // Look for receipt number
                if (string.IsNullOrEmpty(receiptNumber))
                {
                    var receiptMatch = Regex.Match(trimmedLine, @"(RECEIPT|RCP|#|NO\.?)\s*:?\s*([A-Z0-9\-]+)");
                    if (receiptMatch.Success && receiptMatch.Groups[2].Value.Length >= 3)
                    {
                        receiptNumber = receiptMatch.Groups[2].Value;
                        System.Diagnostics.Debug.WriteLine($"[EditOCR-Parse] Found receipt#: {receiptNumber}");
                    }
                }
            }
            
            // Calculate subtotal if not found
            if (subtotal == 0m && total > 0m && tax > 0m)
            {
                subtotal = total - tax;
                System.Diagnostics.Debug.WriteLine($"[EditOCR-Parse] Calculated subtotal: {subtotal:F2}");
            }
            
            System.Diagnostics.Debug.WriteLine($"[EditOCR-Parse] Final result: Store={store}, Total={total:F2}, Tax={tax:F2}");
            
            return (
                StoreName: string.IsNullOrEmpty(store) ? "Unknown Store" : store,
                ReceiptNumber: receiptNumber,
                TotalAmount: total,
                SubtotalAmount: subtotal,
                TaxAmount: tax,
                CashierName: cashier,
                PurchaseDate: date
            );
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
                System.Diagnostics.Debug.WriteLine($"[EditReceipt] Tag checkbox changed: {tag.TagName} (ID: {tag.TagId}), Checked: {checkBox.IsChecked}");
                
                if (checkBox.IsChecked == true)
                {
                    _selectedTagIds.Add(tag.TagId);
                    System.Diagnostics.Debug.WriteLine($"[EditReceipt] Added tag {tag.TagId}. Total selected: {_selectedTagIds.Count}");
                }
                else
                {
                    _selectedTagIds.Remove(tag.TagId);
                    System.Diagnostics.Debug.WriteLine($"[EditReceipt] Removed tag {tag.TagId}. Total selected: {_selectedTagIds.Count}");
                }
                UpdateTagsDisplayText();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[EditReceipt] Tag checkbox event failed - Sender type: {sender?.GetType().Name}, DataContext type: {(sender as CheckBox)?.DataContext?.GetType().Name}");
            }
        }

        private void UpdateTagCheckboxes()
        {
            // The checkboxes will be updated when the dropdown is opened
            // and the user interacts with them. We just need to ensure
            // the _selectedTagIds HashSet is populated, which is done
            // when loading the receipt data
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

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddReceiptItemDialog();
            if (dialog.ShowDialog() == true && dialog.ReceiptItem != null)
            {
                var newItem = new ReceiptItemDto
                {
                    ItemName = dialog.ReceiptItem.ItemName,
                    Quantity = dialog.ReceiptItem.Quantity,
                    UnitPrice = dialog.ReceiptItem.UnitPrice,
                    DiscountAmount = dialog.ReceiptItem.DiscountAmount,
                    TaxAmount = dialog.ReceiptItem.TaxAmount,
                    TaxRate = dialog.ReceiptItem.TaxRate,
                    TotalPrice = dialog.ReceiptItem.TotalPrice,
                    ItemNotes = dialog.ReceiptItem.ItemNotes
                };
                _receiptItems.Add(newItem);
                RefreshItemsList();
            }
        }

        private void EditItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ReceiptItemDto item)
            {
                var index = _receiptItems.IndexOf(item);
                if (index >= 0)
                {
                    var editDto = new CreateReceiptItemDto
                    {
                        ItemId = item.ItemId, // Include ItemId for update
                        ProductId = item.ProductId,
                        ItemName = item.ItemName,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        DiscountAmount = item.DiscountAmount,
                        TaxAmount = item.TaxAmount,
                        TaxRate = item.TaxRate,
                        TotalPrice = item.TotalPrice,
                        ItemNotes = item.ItemNotes
                    };
                    
                    var dialog = new AddReceiptItemDialog(editDto);
                    if (dialog.ShowDialog() == true && dialog.ReceiptItem != null)
                    {
                        // Update the item in the collection (preserving ItemId)
                        item.ItemId = dialog.ReceiptItem.ItemId ?? item.ItemId; // Preserve ItemId
                        item.ProductId = dialog.ReceiptItem.ProductId;
                        item.ItemName = dialog.ReceiptItem.ItemName;
                        item.Quantity = dialog.ReceiptItem.Quantity;
                        item.UnitPrice = dialog.ReceiptItem.UnitPrice;
                        item.DiscountAmount = dialog.ReceiptItem.DiscountAmount;
                        item.TaxAmount = dialog.ReceiptItem.TaxAmount;
                        item.TaxRate = dialog.ReceiptItem.TaxRate;
                        item.TotalPrice = dialog.ReceiptItem.TotalPrice;
                        item.ItemNotes = dialog.ReceiptItem.ItemNotes;
                        RefreshItemsList();
                    }
                }
            }
        }

        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ReceiptItemDto item)
            {
                var result = MessageBox.Show($"Remove '{item.ItemName}' from receipt?", "Confirm Delete", 
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    _receiptItems.Remove(item);
                    RefreshItemsList();
                }
            }
        }

        private void RefreshItemsList()
        {
            ItemsListBox.ItemsSource = null;
            ItemsListBox.ItemsSource = _receiptItems;
        }
    }
}