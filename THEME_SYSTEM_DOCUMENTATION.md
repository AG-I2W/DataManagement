# Theme System Documentation

## Overview
The DataManagement Desktop application now uses a clean, consolidated theme system with only two theme files:

## Theme Files Structure

### 1. LightTheme.xaml (Default)
- **Location**: `src/DataManagement.Desktop/Styles/LightTheme.xaml`
- **Purpose**: Light mode styling for the entire application
- **Key Features**:
  - White content backgrounds (#FFFFFF)
  - Dark text (#212529, #6C757D)
  - Blue accent color (#007ACC)
  - Dark sidebar (#1E2A38) with white text
  - Light borders and card backgrounds

### 2. DarkTheme.xaml
- **Location**: `src/DataManagement.Desktop/Styles/DarkTheme.xaml`
- **Purpose**: Dark mode styling for the entire application
- **Key Features**:
  - Dark content backgrounds
  - Light text colors
  - Cyan accent color (#4FC3F7)
  - Dark sidebar maintained
  - Dark borders and card backgrounds

## Theme Components

Both theme files contain:

### Color Definitions
- Primary colors (sidebar, accents)
- Status colors (success, warning, danger, info)
- Background colors (content, cards, borders)
- Text colors (primary, secondary, muted)

### Brushes
- Solid color brushes for all defined colors
- Dynamic resource bindings for theme switching

### Window Styles
- WindowTitleBarStyle
- TopMenuStyle, TopMenuItemStyle
- ThemeToggleButtonStyle
- SidebarStyle, NavigationButtonStyle
- ContentHeaderStyle, WelcomeContentStyle

### View Styles
- ViewPageTitleStyle, ViewPageSubtitleStyle
- ViewActionButtonStyle
- LoadingTextStyle
- Button styles (Primary, Secondary)

## Theme Switching

### Implementation
The theme switching is handled in `MainWindow.xaml.cs`:

```csharp
private void SwitchTheme(bool isDarkMode)
{
    // Remove current theme
    var themeDictionary = Resources.MergedDictionaries.FirstOrDefault(d => 
        d.Source?.OriginalString.Contains("Theme.xaml") == true);
    
    if (themeDictionary != null)
        Resources.MergedDictionaries.Remove(themeDictionary);

    // Load new theme
    string themeSource = isDarkMode ? "../Styles/DarkTheme.xaml" : "../Styles/LightTheme.xaml";
    var newTheme = new ResourceDictionary { Source = new Uri(themeSource, UriKind.Relative) };
    
    Resources.MergedDictionaries.Insert(0, newTheme);
}
```

### Toggle Button
- **Light Mode**: ☀️ Light
- **Dark Mode**: 🌙 Dark
- Located in the top-right menu area
- Switches entire application theme

## Usage in Views

### ResourceDictionary Setup
Each view includes the theme resources:

```xaml
<UserControl.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="../Styles/LightTheme.xaml"/>
        </ResourceDictionary.MergedDictionaries>
        <!-- Other resources -->
    </ResourceDictionary>
</UserControl.Resources>
```

### Style References
Views use consistent style references:

```xaml
<TextBlock Text="Page Title" Style="{StaticResource ViewPageTitleStyle}"/>
<TextBlock Text="Subtitle" Style="{StaticResource ViewPageSubtitleStyle}"/>
<Button Content="Action" Style="{StaticResource ViewActionButtonStyle}"/>
```

## Key Benefits

1. **Simplified Maintenance**: Only 2 files to maintain instead of 5+
2. **Consistent Styling**: All components use the same theme definitions
3. **Runtime Theme Switching**: Complete theme changes without restart
4. **Clean Architecture**: Organized color palette and style definitions
5. **No Resource Conflicts**: Eliminated ResourceDictionary dependency issues

## File Cleanup

Removed obsolete files:
- ❌ DashboardTheme.xaml
- ❌ MainWindowStyles.xaml
- ❌ ViewStyles.xaml
- ❌ AppStyles.xaml
- ❌ ModernAppStyles.xaml

## Current Status
- ✅ Light theme (default)
- ✅ Dark theme
- ✅ Theme toggle functionality
- ✅ All views using consolidated themes
- ✅ Main window styling
- ✅ Sidebar always dark
- ✅ Clean codebase with minimal style files