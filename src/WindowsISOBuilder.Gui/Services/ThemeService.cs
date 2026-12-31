using Microsoft.Win32;
using System.Windows;
using System.Windows.Media;

namespace WindowsISOBuilder.Gui.Services;

internal static class ThemeService
{
    public const string SystemTheme = "system";
    public const string LightTheme = "light";
    public const string DarkTheme = "dark";

    public static string Normalize(string? theme) => theme?.Trim().ToLowerInvariant() switch
    {
        LightTheme => LightTheme,
        DarkTheme => DarkTheme,
        _ => SystemTheme
    };

    public static void Apply(string? theme)
    {
        if (Application.Current is null) return;

        var normalized = Normalize(theme);
        Application.Current.ThemeMode = normalized switch
        {
            LightTheme => ThemeMode.Light,
            DarkTheme => ThemeMode.Dark,
            _ => ThemeMode.System
        };

        ApplyShellPalette(normalized == DarkTheme || normalized == SystemTheme && IsWindowsAppThemeDark());
    }

    private static void ApplyShellPalette(bool dark)
    {
        if (Application.Current is null) return;

        var resources = Application.Current.Resources;
        resources["WibPageBackgroundBrush"] = Brush(dark ? 0x0D0D0D : 0xF5F7F7);
        resources["WibSurfaceBrush"] = Brush(dark ? 0x191919 : 0xFFFFFF);
        resources["WibCardBrush"] = Brush(dark ? 0x191919 : 0xFFFFFF);
        resources["WibSubtleBrush"] = Brush(dark ? 0x0D0D0D : 0xF5F7F7);
        resources["WibBorderBrush"] = Brush(dark ? 0x303030 : 0xDCE3E2);
        resources["WibTextBrush"] = Brush(dark ? 0xF5F5F5 : 0x172322);
        resources["WibMutedTextBrush"] = Brush(dark ? 0xAAAAAA : 0x526361);
        resources["WibControlBrush"] = Brush(dark ? 0x191919 : 0xFFFFFF);
        resources["WibControlHoverBrush"] = Brush(dark ? 0x303030 : 0xDCE3E2);
        resources["WibControlPressedBrush"] = Brush(dark ? 0x303030 : 0xDCE3E2);
        resources["WibDisabledControlBrush"] = Brush(dark ? 0x303030 : 0xDCE3E2);
        resources["WibDisabledTextBrush"] = Brush(dark ? 0xAAAAAA : 0x526361);
        resources["WibPrimaryButtonBrush"] = Brush(dark ? 0x45BDB5 : 0x247E78);
        resources["WibPrimaryButtonTextBrush"] = Brush(dark ? 0x0D0D0D : 0xFFFFFF);
    }

    private static bool IsWindowsAppThemeDark()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is int value && value == 0;
        }
        catch
        {
            return false;
        }
    }

    private static SolidColorBrush Brush(int rgb)
    {
        var brush = new SolidColorBrush(Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb));
        brush.Freeze();
        return brush;
    }
}
