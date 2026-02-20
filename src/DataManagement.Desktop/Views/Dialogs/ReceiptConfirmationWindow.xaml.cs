using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using DataManagement.Core.DTOs;
using System.Net.Http;
using System.Net.Http.Json;
using System.IO;

namespace DataManagement.Desktop.Views
{
    public partial class ReceiptConfirmationWindow : Window
    {
        private readonly HttpClient _httpClient;
        private CreateReceiptDto _receiptData;
        private byte[] _imageData;

        public CreateReceiptDto? ConfirmedReceiptData { get; private set; }

        public ReceiptConfirmationWindow(CreateReceiptDto receiptData, byte[] imageData)
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5094/");
            _receiptData = receiptData;
            _imageData = imageData;
            
            LoadStores();
            PopulateFields();
            LoadImagePreview();
        }

        private async void LoadStores()
        {
            try
            {
                var stores = await _httpClient.GetFromJsonAsync<List<StoreDto>>("api/stores");
                if (stores != null)
                {
                    StoreComboBox.ItemsSource = stores;
                    if (_receiptData.StoreId.HasValue)
                    {
                        StoreComboBox.SelectedValue = _receiptData.StoreId.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading stores: {ex.Message}");
            }
        }

        private void PopulateFields()
        {
            PurchaseDatePicker.SelectedDate = _receiptData.PurchaseDate;
            TotalAmountTextBox.Text = _receiptData.TotalAmount.ToString("F2");
            SubtotalAmountTextBox.Text = _receiptData.SubtotalAmount.ToString("F2");
            TaxAmountTextBox.Text = _receiptData.TaxAmount.ToString("F2");
            DiscountAmountTextBox.Text = _receiptData.DiscountAmount.ToString("F2");
            ReceiptNumberTextBox.Text = _receiptData.ReceiptNumber ?? "";
            CashierNameTextBox.Text = _receiptData.CashierName ?? "";
            NotesTextBox.Text = _receiptData.Notes ?? "";

            // Set payment method
            foreach (ComboBoxItem item in PaymentMethodComboBox.Items)
            {
                if (item.Content.ToString() == _receiptData.PaymentMethod)
                {
                    PaymentMethodComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void LoadImagePreview()
        {
            try
            {
                using var stream = new MemoryStream(_imageData);
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.StreamSource = stream;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();
                
                ReceiptImagePreview.Source = bitmap;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading image preview: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void SaveReceipt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (!PurchaseDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Purchase date is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    PurchaseDatePicker.Focus();
                    return;
                }

                if (!decimal.TryParse(TotalAmountTextBox.Text, out var totalAmount) || totalAmount <= 0)
                {
                    MessageBox.Show("Please enter a valid total amount greater than 0.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    TotalAmountTextBox.Focus();
                    return;
                }

                if (PaymentMethodComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Please select a payment method.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    PaymentMethodComboBox.Focus();
                    return;
                }

                // Update receipt data with confirmed values
                ConfirmedReceiptData = new CreateReceiptDto
                {
                    StoreId = StoreComboBox.SelectedValue as int?,
                    PurchaseDate = PurchaseDatePicker.SelectedDate.Value,
                    TotalAmount = totalAmount,
                    SubtotalAmount = decimal.TryParse(SubtotalAmountTextBox.Text, out var subtotal) ? subtotal : 0,
                    TaxAmount = decimal.TryParse(TaxAmountTextBox.Text, out var tax) ? tax : 0,
                    DiscountAmount = decimal.TryParse(DiscountAmountTextBox.Text, out var discount) ? discount : 0,
                    TipAmount = 0,
                    PaymentMethod = ((ComboBoxItem)PaymentMethodComboBox.SelectedItem).Content.ToString() ?? "Cash",
                    ReceiptNumber = string.IsNullOrWhiteSpace(ReceiptNumberTextBox.Text) ? null : ReceiptNumberTextBox.Text.Trim(),
                    CashierName = string.IsNullOrWhiteSpace(CashierNameTextBox.Text) ? null : CashierNameTextBox.Text.Trim(),
                    Notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text.Trim(),
                    IsReturn = false
                };

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error validating receipt data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _httpClient?.Dispose();
            base.OnClosed(e);
        }
    }
}