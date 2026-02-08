using CommunityToolkit.Mvvm.ComponentModel;
using MediatRPad.Abstractions.Services;
namespace MediatRPad.Avalonia.Documents;
/// <summary>
/// View model for the document editor that implements IDocumentEditor.
/// </summary>
public partial class DocumentEditorViewModel : ObservableObject, IDocumentEditor
{
    private string _text = string.Empty;
    private string? _filePath;
    private bool _isDirty;
    private bool _isReadOnly;
    [ObservableProperty]
    private string _title = "Untitled";
    public string Text
    {
        get => _text;
        set
        {
            var oldText = _text;
            if (SetProperty(ref _text, value))
            {
                if (!_isReadOnly && oldText != value)
                {
                    IsDirty = true;
                }
                TextChanged?.Invoke(this, new TextChangedEventArgs(oldText, value));
            }
        }
    }
    public string? FilePath
    {
        get => _filePath;
        set
        {
            if (SetProperty(ref _filePath, value))
            {
                Title = string.IsNullOrEmpty(value) ? "Untitled" : System.IO.Path.GetFileName(value);
            }
        }
    }
    public bool IsDirty
    {
        get => _isDirty;
        private set
        {
            if (SetProperty(ref _isDirty, value))
            {
                UpdateTitle();
            }
        }
    }
    public bool IsReadOnly
    {
        get => _isReadOnly;
        set => SetProperty(ref _isReadOnly, value);
    }
    public event EventHandler<TextChangedEventArgs>? TextChanged;
    public void Clear()
    {
        Text = string.Empty;
        FilePath = null;
        IsDirty = false;
    }
    public void MarkAsSaved()
    {
        IsDirty = false;
    }
    private void UpdateTitle()
    {
        var baseName = string.IsNullOrEmpty(FilePath) ? "Untitled" : System.IO.Path.GetFileName(FilePath);
        Title = IsDirty ? $"{baseName} *" : baseName;
    }
}
