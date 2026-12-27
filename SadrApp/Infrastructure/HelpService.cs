using System.Windows;
using SadrApp.Views;

namespace SadrApp.Infrastructure;

/// <summary>Single entry point for opening the Persian help browser from any window.</summary>
public static class HelpService
{
    public const string QuickStart = "start";
    public const string Shortcuts = "shortcuts";
    public const string About = "about";

    private static HelpWindow? _openWindow;

    /// <summary>Opens the help window (or brings it forward) and jumps to the given section.</summary>
    public static void ShowHelp(Window? owner = null, string? sectionId = null)
    {
        try
        {
            if (_openWindow is { IsLoaded: true })
            {
                if (_openWindow.WindowState == WindowState.Minimized)
                    _openWindow.WindowState = WindowState.Normal;
                _openWindow.Activate();
                if (!string.IsNullOrWhiteSpace(sectionId))
                    _openWindow.SelectSection(sectionId);
                return;
            }

            var win = new HelpWindow(sectionId, owner ?? Application.Current?.MainWindow);
            win.Closed += (_, _) => _openWindow = null;
            _openWindow = win;
            win.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(owner, "نمایش راهنما ممکن نشد:\n" + ex.Message, "خطا",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
