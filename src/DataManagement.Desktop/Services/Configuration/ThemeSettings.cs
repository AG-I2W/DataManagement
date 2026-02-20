namespace DataManagement.Desktop.Services;

public class ThemeSettings
{
    // Primary Colors
    public string PrimaryColor { get; set; } = "#2563EB"; // Modern blue
    public string PrimaryColorHover { get; set; } = "#1D4ED8";
    public string PrimaryColorPressed { get; set; } = "#1E40AF";
    public string PrimaryColorLight { get; set; } = "#DBEAFE";
    public string PrimaryColorDark { get; set; } = "#1E3A8A";
    
    // Secondary Colors
    public string SecondaryColor { get; set; } = "#64748B"; // Slate
    public string SecondaryColorHover { get; set; } = "#475569";
    public string SecondaryColorLight { get; set; } = "#F1F5F9";
    
    // Background Colors
    public string BackgroundPrimary { get; set; } = "#FFFFFF";
    public string BackgroundSecondary { get; set; } = "#F8FAFC";
    public string BackgroundTertiary { get; set; } = "#F1F5F9";
    public string BackgroundCard { get; set; } = "#FFFFFF";
    public string BackgroundModal { get; set; } = "#FFFFFF";
    
    // Text Colors
    public string TextPrimary { get; set; } = "#0F172A";
    public string TextSecondary { get; set; } = "#64748B";
    public string TextMuted { get; set; } = "#94A3B8";
    public string TextInverse { get; set; } = "#FFFFFF";
    
    // Border Colors
    public string BorderPrimary { get; set; } = "#E2E8F0";
    public string BorderSecondary { get; set; } = "#CBD5E1";
    public string BorderFocus { get; set; } = "#2563EB";
    public string BorderError { get; set; } = "#EF4444";
    
    // Status Colors
    public string SuccessColor { get; set; } = "#10B981";
    public string WarningColor { get; set; } = "#F59E0B";
    public string ErrorColor { get; set; } = "#EF4444";
    public string InfoColor { get; set; } = "#3B82F6";
    
    // Surface Colors
    public string SurfaceElevated { get; set; } = "#FFFFFF";
    public string SurfaceDepressed { get; set; } = "#F1F5F9";
    public string SurfaceHover { get; set; } = "#F8FAFC";
    
    // Shadow Properties
    public string ShadowColor { get; set; } = "#000000";
    public double ShadowOpacity { get; set; } = 0.1;
    public int ShadowDepth { get; set; } = 4;
    public int ShadowBlurRadius { get; set; } = 12;
    public int ShadowSpread { get; set; } = 0;
    
    // Border Radius
    public int BorderRadiusSmall { get; set; } = 4;
    public int BorderRadiusMedium { get; set; } = 6;
    public int BorderRadiusLarge { get; set; } = 8;
    public int BorderRadiusXLarge { get; set; } = 12;
    
    // Spacing (in pixels)
    public int SpacingXSmall { get; set; } = 4;
    public int SpacingSmall { get; set; } = 8;
    public int SpacingMedium { get; set; } = 16;
    public int SpacingLarge { get; set; } = 24;
    public int SpacingXLarge { get; set; } = 32;
    public int SpacingXXLarge { get; set; } = 48;
    
    // Typography
    public string FontFamilyPrimary { get; set; } = "Segoe UI, system-ui, sans-serif";
    public string FontFamilyMonospace { get; set; } = "Consolas, Monaco, monospace";
    public int FontSizeXSmall { get; set; } = 10;
    public int FontSizeSmall { get; set; } = 12;
    public int FontSizeMedium { get; set; } = 14;
    public int FontSizeLarge { get; set; } = 16;
    public int FontSizeXLarge { get; set; } = 18;
    public int FontSizeXXLarge { get; set; } = 24;
    
    // Animation
    public int AnimationDurationFast { get; set; } = 150;
    public int AnimationDurationMedium { get; set; } = 250;
    public int AnimationDurationSlow { get; set; } = 400;
    public string AnimationEasing { get; set; } = "cubic-bezier(0.4, 0, 0.2, 1)";
}