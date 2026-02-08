using CommunityToolkit.Mvvm.ComponentModel;
using Dock.Model.Mvvm.Controls;

namespace MediatRPad.Avalonia.Panels;

/// <summary>
/// View model for the output panel.
/// </summary>
public partial class OutputPanelViewModel : Tool
{
    [ObservableProperty]
    private string _output = string.Empty;

    public void AppendLine(string text)
    {
        Output += text + Environment.NewLine;
    }

    public void Clear()
    {
        Output = string.Empty;
    }
}

