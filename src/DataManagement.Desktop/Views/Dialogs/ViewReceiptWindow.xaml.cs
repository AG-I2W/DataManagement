using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Media.Imaging;
using DataManagement.Core.DTOs;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Linq;

namespace DataManagement.Desktop.Views
{
    public partial class ViewReceiptWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly int _receiptId;

        public ViewReceiptWindow(int receiptId)
        {
            InitializeComponent();
            
            _receiptId = receiptId;
            
            // Get base URL from configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .Build();
            
            var baseUrl = configuration.GetValue<string>("ApiSettings:BaseUrl") ?? "http://localhost:5094";
            
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseUrl + "/");
            
            LoadReceiptDetails();
        }

        private async void LoadReceiptDetails()
        {
            try
            {
                var receipt = await _httpClient.GetFromJsonAsync<ReceiptDto>($"api/receipts/{_receiptId}");
                
                if (receipt != null)
                {
                    // Populate receipt details
                    StoreNameTextBlock.Text = receipt.StoreName ?? "N/A";
                    ReceiptNumberTextBlock.Text = receipt.ReceiptNumber ?? "N/A";
                    PurchaseDateTextBlock.Text = receipt.PurchaseDate.ToString("MMMM dd, yyyy");
                    PaymentMethodTextBlock.Text = FormatPaymentMethod(receipt.PaymentMethod);
                    CashierNameTextBlock.Text = receipt.CashierName ?? "N/A";
                    
                    // Amount breakdown
                    SubtotalTextBlock.Text = receipt.SubtotalAmount.ToString("C");
                    TaxTextBlock.Text = receipt.TaxAmount.ToString("C");
                    DiscountTextBlock.Text = receipt.DiscountAmount > 0 ? $"-{receipt.DiscountAmount:C}" : receipt.DiscountAmount.ToString("C");
                    TipTextBlock.Text = receipt.TipAmount.ToString("C");
                    TotalAmountTextBlock.Text = receipt.TotalAmount.ToString("C");
                    
                    // Notes
                    if (!string.IsNullOrWhiteSpace(receipt.Notes))
                    {
                        NotesTextBlock.Text = receipt.Notes;
                        NotesBorder.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        NotesBorder.Visibility = Visibility.Collapsed;
                    }
                    
                    // Load tags if available
                    if (receipt.Tags != null && receipt.Tags.Any())
                    {
                        TagsItemsControl.ItemsSource = receipt.Tags;
                        TagsItemsControl.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        TagsItemsControl.Visibility = Visibility.Collapsed;
                    }
                    
                    // Load items if available
                    if (receipt.Items != null && receipt.Items.Any())
                    {
                        ItemsDataGrid.ItemsSource = receipt.Items;
                        ItemsBorder.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        ItemsBorder.Visibility = Visibility.Collapsed;
                    }
                    
                    // Load image if available
                    if (receipt.ImageData != null && receipt.ImageData.Length > 0)
                    {
                        await LoadReceiptImage(receipt);
                    }
                    else if (!string.IsNullOrWhiteSpace(receipt.ImagePath) || !string.IsNullOrWhiteSpace(receipt.ImageUrl))
                    {
                        await LoadReceiptImage(receipt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading receipt: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private async Task LoadReceiptImage(ReceiptDto receipt)
        {
            try
            {
                // First try to load from binary ImageData
                if (receipt.ImageData != null && receipt.ImageData.Length > 0)
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = new MemoryStream(receipt.ImageData);
                    bitmap.EndInit();
                    bitmap.Freeze(); // Important for cross-thread access
                    
                    ReceiptImage.Source = bitmap;
                    NoImagePlaceholder.Visibility = Visibility.Collapsed;
                    ImageScrollViewer.Visibility = Visibility.Visible;
                    return;
                }
                
                // If ImagePath is a local file path
                if (!string.IsNullOrWhiteSpace(receipt.ImagePath) && File.Exists(receipt.ImagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(receipt.ImagePath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    
                    ReceiptImage.Source = bitmap;
                    NoImagePlaceholder.Visibility = Visibility.Collapsed;
                    ImageScrollViewer.Visibility = Visibility.Visible;
                }
                // If ImageUrl is a web URL
                else if (!string.IsNullOrWhiteSpace(receipt.ImageUrl))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(receipt.ImageUrl, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    
                    ReceiptImage.Source = bitmap;
                    NoImagePlaceholder.Visibility = Visibility.Collapsed;
                    ImageScrollViewer.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                // Image failed to load, keep placeholder visible
                System.Diagnostics.Debug.WriteLine($"Failed to load receipt image: {ex.Message}");
            }
        }

        private string FormatPaymentMethod(string paymentMethod)
        {
            if (string.IsNullOrWhiteSpace(paymentMethod))
                return "N/A";
                
            // Convert database format to display format
            return paymentMethod switch
            {
                "CASH" => "Cash",
                "CREDIT_CARD" => "Credit Card",
                "DEBIT_CARD" => "Debit Card",
                "DIGITAL_WALLET" => "Digital Wallet",
                "CHECK" => "Check",
                "GIFT_CARD" => "Gift Card",
                "OTHER" => "Other",
                _ => paymentMethod
            };
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _httpClient?.Dispose();
            base.OnClosed(e);
        }
    }
}
