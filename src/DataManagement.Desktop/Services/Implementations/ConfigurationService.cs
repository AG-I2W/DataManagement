using Microsoft.Extensions.Options;
using DataManagement.Desktop.Services;

namespace DataManagement.Desktop.Services.Implementations;

public class ConfigurationService : IConfigurationService
{
    private readonly ApiSettings _apiSettings;
    private readonly WindowSettings _windowSettings;
    private readonly ThemeSettings _themeSettings;
    private readonly IconSettings _iconSettings;
    private readonly DataSettings _dataSettings;
    private readonly PerformanceSettings _performanceSettings;

    public ConfigurationService(
        IOptions<ApiSettings> apiSettings,
        IOptions<WindowSettings> windowSettings,
        IOptions<ThemeSettings> themeSettings,
        IOptions<IconSettings> iconSettings,
        IOptions<DataSettings> dataSettings,
        IOptions<PerformanceSettings> performanceSettings)
    {
        _apiSettings = apiSettings.Value;
        _windowSettings = windowSettings.Value;
        _themeSettings = themeSettings.Value;
        _iconSettings = iconSettings.Value;
        _dataSettings = dataSettings.Value;
        _performanceSettings = performanceSettings.Value;
    }

    // API Settings
    public string ApiBaseUrl => _apiSettings.BaseUrl;
    public int ApiTimeout => _apiSettings.Timeout;

    // Window Settings
    public string DefaultTheme => _windowSettings.Theme;
    public int DefaultWidth => _windowSettings.DefaultWidth;
    public int DefaultHeight => _windowSettings.DefaultHeight;
    public int MinWidth => _windowSettings.MinWidth;
    public int MinHeight => _windowSettings.MinHeight;
    public int LoginWindowWidth => _windowSettings.LoginWindowWidth;
    public int LoginWindowHeight => _windowSettings.LoginWindowHeight;
    public int LoginWindowMinHeight => _windowSettings.LoginWindowMinHeight;
    public int LoginWindowMaxHeight => _windowSettings.LoginWindowMaxHeight;
    public int SidebarWidth => _windowSettings.SidebarWidth;

    // Theme Settings
    public string PrimaryColor => _themeSettings.PrimaryColor;
    public string PrimaryColorHover => _themeSettings.PrimaryColorHover;
    public string PrimaryColorPressed => _themeSettings.PrimaryColorPressed;
    public string BackgroundColor => _themeSettings.BackgroundPrimary;
    public string BorderColor => _themeSettings.BorderPrimary;
    public string SuccessColor => _themeSettings.SuccessColor;
    public double ShadowOpacity => _themeSettings.ShadowOpacity;
    public int ShadowDepth => _themeSettings.ShadowDepth;
    public int ShadowBlurRadius => _themeSettings.ShadowBlurRadius;

    // Icon Settings
    public int SmallIconSize => _iconSettings.SmallIconSize;
    public int MediumIconSize => _iconSettings.MediumIconSize;
    public int LargeIconSize => _iconSettings.LargeIconSize;
    public int AvatarSize => _iconSettings.AvatarSize;
    public int SplitterWidth => _iconSettings.SplitterWidth;

    // Data Settings
    public int ListBoxHeight => _dataSettings.ListBoxHeight;
    public int ThumbnailSize => _dataSettings.ThumbnailSize;

    // Performance Settings
    public int DefaultPageSize => _performanceSettings.DefaultPageSize;
    public int MaxPageSize => _performanceSettings.MaxPageSize;
}