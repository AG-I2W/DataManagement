namespace DataManagement.Desktop.Services;

public class DataSettings
{
    public int CacheTimeout { get; set; } = 600;
    public long MaxImageSize { get; set; } = 10485760; // 10MB
    public string[] SupportedImageFormats { get; set; } = { "jpg", "jpeg", "png", "bmp", "gif" };
    public int ListBoxHeight { get; set; } = 200;
    public int ThumbnailSize { get; set; } = 150;
}