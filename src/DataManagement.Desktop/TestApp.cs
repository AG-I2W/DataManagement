using System.Windows;
using DataManagement.Desktop.Views;

namespace DataManagement.Desktop
{
    public partial class TestApp : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Show options for testing different windows
            var choice = MessageBox.Show(
                "Choose which window to test:\n\n" +
                "YES - Modern Theme Demo\n" +
                "NO - Modern Login Window\n" +
                "CANCEL - Exit",
                "Theme Test Application",
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question);

            switch (choice)
            {
                case MessageBoxResult.Yes:
                    var themeDemo = new ModernThemeDemo();
                    themeDemo.Show();
                    break;
                case MessageBoxResult.No:
                    // For testing purposes, create a simple login window without full ViewModel
                    // In production, use the proper App.xaml.cs flow with dependency injection
                    MessageBox.Show("Login functionality requires full application startup.\nPlease run the main application instead.", 
                                   "Test Mode", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;
                default:
                    Application.Current.Shutdown();
                    return;
            }
        }
    }
}