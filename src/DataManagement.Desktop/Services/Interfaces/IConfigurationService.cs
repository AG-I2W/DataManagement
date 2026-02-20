using Microsoft.Extensions.Options;

namespace DataManagement.Desktop.Services;

public interface IConfigurationService
{
    // API Settings
    string ApiBaseUrl { get; }
    int ApiTimeout { get; }
    
    // Window Settings
    string DefaultTheme { get; }
    int DefaultWidth { get; }
    int DefaultHeight { get; }
    int MinWidth { get; }
    int MinHeight { get; }
    int LoginWindowWidth { get; }
    int LoginWindowHeight { get; }
    int LoginWindowMinHeight { get; }
    int LoginWindowMaxHeight { get; }
    int SidebarWidth { get; }
    
    // Theme Settings
    string PrimaryColor { get; }
    string PrimaryColorHover { get; }
    string PrimaryColorPressed { get; }
    string BackgroundColor { get; }
    string BorderColor { get; }
    string SuccessColor { get; }
    double ShadowOpacity { get; }
    int ShadowDepth { get; }
    int ShadowBlurRadius { get; }
    
    // Icon Settings
    int SmallIconSize { get; }
    int MediumIconSize { get; }
    int LargeIconSize { get; }
    int AvatarSize { get; }
    int SplitterWidth { get; }
    
    // Data Settings
    int ListBoxHeight { get; }
    int ThumbnailSize { get; }
    
    // Performance Settings
    int DefaultPageSize { get; }
    int MaxPageSize { get; }
}