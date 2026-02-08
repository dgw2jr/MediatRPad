using Avalonia.Controls;
using Avalonia.Interactivity;

namespace MediatRPad.Avalonia.Settings;

public partial class SettingsView : Window
{
    public SettingsView()
    {
        InitializeComponent();
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}


