namespace DataManagement.Desktop.Helpers
{
    public class SimpleApiSettings
    {
        public string BaseUrl { get; set; } = "http://localhost:5094";
        public int Timeout { get; set; } = 30;
    }

    public class SimpleDataSettings
    {
        public int CacheTimeout { get; set; } = 600;
        public long MaxImageSize { get; set; } = 10485760;
        public string[] SupportedImageFormats { get; set; } = { "jpg", "jpeg", "png", "bmp", "gif" };
    }

    public class SimpleWindowSettings
    {
        public int DefaultWidth { get; set; } = 1200;
        public int DefaultHeight { get; set; } = 800;
    }

    public class SimpleThemeSettings
    {
        public string PrimaryColor { get; set; } = "#2563EB";
    }

    public class SimpleIconSettings
    {
        public string DefaultIcon { get; set; } = "default";
    }

    public class SimplePerformanceSettings
    {
        public int MaxItems { get; set; } = 1000;
    }
}