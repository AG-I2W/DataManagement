namespace DataManagement.Desktop.Services.Implementations;

public class DialogService : IDialogService
{
    public async Task<bool> ShowConfirmationAsync(string title, string message)
    {
        await Task.CompletedTask;
        var result = System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
        return result == System.Windows.MessageBoxResult.Yes;
    }

    public async Task ShowErrorAsync(string title, string message)
    {
        await Task.CompletedTask;
        System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
    }

    public async Task ShowInfoAsync(string title, string message)
    {
        await Task.CompletedTask;
        System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
    }

    public async Task<string?> ShowInputAsync(string title, string message, string defaultValue = "")
    {
        await Task.CompletedTask;
        // This would require a custom input dialog in a real implementation
        return Microsoft.VisualBasic.Interaction.InputBox(message, title, defaultValue);
    }

    public async Task<string?> ShowOpenFileDialogAsync(string filter, bool multiSelect = false)
    {
        await Task.CompletedTask;
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = filter,
            Multiselect = multiSelect
        };

        if (dialog.ShowDialog() == true)
        {
            return multiSelect ? string.Join(";", dialog.FileNames) : dialog.FileName;
        }

        return null;
    }

    public async Task<string?> ShowSaveFileDialogAsync(string filter, string defaultFileName = "")
    {
        await Task.CompletedTask;
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = filter,
            FileName = defaultFileName
        };

        if (dialog.ShowDialog() == true)
        {
            return dialog.FileName;
        }

        return null;
    }
}