using System.Windows;

namespace DataManagement.Desktop.Views
{
    public partial class ReceiptDetailWindow : Window
    {
        public ReceiptDetailWindow(int receiptId)
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Title = "Receipt Details";
            Width = 400;
            Height = 300;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            
            var button = new System.Windows.Controls.Button
            {
                Content = "Close",
                Width = 100,
                Height = 30
            };
            button.Click += (s, e) => { Close(); };
            
            Content = button;
        }
    }
}