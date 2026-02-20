using System.Collections.Concurrent;

namespace DataManagement.Desktop.Services;

public interface ICacheService
{
    T? Get<T>(string key);
    void Set<T>(string key, T value, TimeSpan? expiration = null);
    void Remove(string key);
    void Clear();
    bool Contains(string key);
}

public interface IImageService
{
    Task<byte[]> ResizeImageAsync(byte[] imageData, int maxWidth, int maxHeight);
    Task<byte[]> CreateThumbnailAsync(byte[] imageData, int size = 150);
    bool IsValidImageFormat(string fileName);
    string GetImageMimeType(string fileName);
}

public interface INavigationService
{
    void NavigateTo(string viewName, object? parameter = null);
    void GoBack();
    bool CanGoBack { get; }
    event EventHandler<NavigationEventArgs>? Navigated;
}

public interface IDialogService
{
    Task<bool> ShowConfirmationAsync(string title, string message);
    Task ShowErrorAsync(string title, string message);
    Task ShowInfoAsync(string title, string message);
    Task<string?> ShowInputAsync(string title, string message, string defaultValue = "");
    Task<string?> ShowOpenFileDialogAsync(string filter, bool multiSelect = false);
    Task<string?> ShowSaveFileDialogAsync(string filter, string defaultFileName = "");
}

public interface ISettingsService
{
    T GetSetting<T>(string key, T defaultValue = default!);
    void SetSetting<T>(string key, T value);
    void SaveSettings();
    event EventHandler<SettingChangedEventArgs>? SettingChanged;
}

// Event args classes
public class NavigationEventArgs : EventArgs
{
    public string ViewName { get; set; } = string.Empty;
    public string ViewSubtitle { get; set; } = string.Empty;
    public object? Parameter { get; set; }
}

public class SettingChangedEventArgs : EventArgs
{
    public string Key { get; set; } = string.Empty;
    public object? Value { get; set; }
}