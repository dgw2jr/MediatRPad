using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using MediatRPad.Abstractions.Services;
using MediatRPad.Avalonia.Documents;
using MediatRPad.Avalonia.Panels;
namespace MediatRPad.Avalonia.Shell;
/// <summary>
/// Main shell view model that hosts the layout and menus.
/// </summary>
public partial class ShellViewModel : ObservableObject
{
    [ObservableProperty]
    private DocumentEditorViewModel _documentEditor;
    [ObservableProperty]
    private OutputPanelViewModel _outputPanel;
    [ObservableProperty]
    private ObservableCollection<MenuViewModel> _menus = new();
    [ObservableProperty]
    private string _statusText = "Ready";
    [ObservableProperty]
    private string _title = "MediatRPad";
    public ShellViewModel(DocumentEditorViewModel documentEditor, OutputPanelViewModel outputPanel)
    {
        _documentEditor = documentEditor;
        _outputPanel = outputPanel;
    }
    public void SetStatus(string status)
    {
        StatusText = status;
    }
}
