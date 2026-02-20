namespace DataManagement.Desktop.Services;

public class PerformanceSettings
{
    public int DefaultPageSize { get; set; } = 20;
    public int MaxPageSize { get; set; } = 100;
    public int DebounceDelayMs { get; set; } = 300;
    public int AutoRefreshIntervalSeconds { get; set; } = 30;
}