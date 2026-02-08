using CommunityToolkit.Mvvm.ComponentModel;
namespace MediatRPad.Avalonia.Panels;
/// <summary>
/// View model for the output panel.
/// </summary>
public partial class OutputPanelViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "Output";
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
