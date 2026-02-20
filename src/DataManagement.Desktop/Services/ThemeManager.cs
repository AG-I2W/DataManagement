using System.Windows;
using System.Windows.Media;

namespace DataManagement.Desktop.Services
{
    public static class ThemeManager
    {
        private static bool _isDarkMode = true;

        public static bool IsDarkMode => _isDarkMode;

        public static void ApplyTheme(bool isDarkMode)
        {
            _isDarkMode = isDarkMode;
            
            var app = Application.Current;
            if (app?.Resources == null) return;

            var themeColors = isDarkMode ? GetDarkTheme() : GetLightTheme();

            foreach (var kvp in themeColors)
            {
                var color = (Color)ColorConverter.ConvertFromString(kvp.Value);
                var brush = new SolidColorBrush(color);

                // Update application resources
                app.Resources[kvp.Key] = brush;

                // Also check merged dictionaries
                foreach (var dict in app.Resources.MergedDictionaries)
                {
                    if (dict.Contains(kvp.Key))
                    {
                        dict[kvp.Key] = brush;
                    }
                }
            }
        }

        private static Dictionary<string, string> GetDarkTheme()
        {
            return new Dictionary<string, string>
            {
                // Sidebar stays dark always - defined in StaticResource
                ["DashboardContentBgBrush"] = "#1A1D23",
                ["DashboardCardBgBrush"] = "#2A2F36",
                ["DashboardTextPrimaryBrush"] = "#FFFFFF",
                ["DashboardTextSecondaryBrush"] = "#B0BEC5",
                ["DashboardTextInverseBrush"] = "#FFFFFF",
                ["DashboardBorderBrush"] = "#37474F",
                ["DashboardPrimaryBrush"] = "#1E2A38"
            };
        }

        private static Dictionary<string, string> GetLightTheme()
        {
            return new Dictionary<string, string>
            {
                // Keep sidebar always dark - don't override these
                // ["DashboardSidebarBrush"] = "#1E2A38", // Always dark
                // ["DashboardSecondaryBrush"] = "#263238", // Always dark
                // ["DashboardAccentBrush"] = "#2A2F36", // Always dark
                ["DashboardContentBgBrush"] = "#F8F9FA",
                ["DashboardCardBgBrush"] = "#FFFFFF",
                ["DashboardTextPrimaryBrush"] = "#212529",
                ["DashboardTextSecondaryBrush"] = "#6C757D",
                ["DashboardTextInverseBrush"] = "#FFFFFF",
                ["DashboardBorderBrush"] = "#DEE2E6",
                ["DashboardPrimaryBrush"] = "#FFFFFF"
            };
        }

        public static void ToggleTheme()
        {
            ApplyTheme(!_isDarkMode);
        }
    }
}