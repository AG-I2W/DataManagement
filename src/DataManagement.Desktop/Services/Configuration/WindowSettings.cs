namespace DataManagement.Desktop.Services;

public class WindowSettings
{
    public string Theme { get; set; } = string.Empty;
    public bool RememberWindowState { get; set; } = true;
    public int AutoSaveInterval { get; set; } = 300;
    public int DefaultWidth { get; set; } = 1200;
    public int DefaultHeight { get; set; } = 800;
    public int MinWidth { get; set; } = 900;
    public int MinHeight { get; set; } = 600;
    public int LoginWindowWidth { get; set; } = 450;
    public int LoginWindowHeight { get; set; } = 650;
    public int LoginWindowMinHeight { get; set; } = 500;
    public int LoginWindowMaxHeight { get; set; } = 800;
    public int SidebarWidth { get; set; } = 250;
}