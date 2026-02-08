using Avalonia.Controls;
using Avalonia.Platform.Storage;
using MediatRPad.Abstractions.Services;
using MsgBox = MsBox.Avalonia.MessageBoxManager;
using AbstractionsFilter = MediatRPad.Abstractions.Services.FileDialogFilter;

namespace MediatRPad.Avalonia.Services;

/// <summary>
/// Avalonia implementation of IDialogService.
/// </summary>
public class AvaloniaDialogService : IDialogService
{
    private readonly Func<Window?> _getMainWindow;

    public AvaloniaDialogService(Func<Window?> getMainWindow)
    {
        _getMainWindow = getMainWindow;
    }

    public async Task<string?> ShowOpenFileDialogAsync(string? title = null, IEnumerable<AbstractionsFilter>? filters = null)
    {
        var window = _getMainWindow();
        if (window == null) return null;

        var storageProvider = window.StorageProvider;
        
        var options = new FilePickerOpenOptions
        {
            Title = title ?? "Open File",
            AllowMultiple = false,
            FileTypeFilter = ConvertFilters(filters)
        };

        var result = await storageProvider.OpenFilePickerAsync(options);
        return result.FirstOrDefault()?.Path.LocalPath;
    }

    public async Task<string?> ShowSaveFileDialogAsync(string? title = null, string? defaultFileName = null, IEnumerable<AbstractionsFilter>? filters = null)
    {
        var window = _getMainWindow();
        if (window == null) return null;

        var storageProvider = window.StorageProvider;

        var options = new FilePickerSaveOptions
        {
            Title = title ?? "Save File",
            SuggestedFileName = defaultFileName,
            FileTypeChoices = ConvertFilters(filters)
        };

        var result = await storageProvider.SaveFilePickerAsync(options);
        return result?.Path.LocalPath;
    }

    public async Task ShowMessageAsync(string title, string message)
    {
        var box = MsgBox.GetMessageBoxStandard(title, message);
        await box.ShowAsync();
    }

    public async Task<bool> ShowConfirmationAsync(string title, string message)
    {
        var box = MsgBox.GetMessageBoxStandard(title, message, 
            MsBox.Avalonia.Enums.ButtonEnum.YesNo);
        var result = await box.ShowAsync();
        return result == MsBox.Avalonia.Enums.ButtonResult.Yes;
    }

    public async Task<int> ShowDialogAsync(string title, string message, params string[] buttons)
    {
        // For custom buttons, we'll use a simple approach with Yes/No/Cancel
        var box = MsgBox.GetMessageBoxStandard(title, message, 
            MsBox.Avalonia.Enums.ButtonEnum.YesNoCancel);
        var result = await box.ShowAsync();
        
        return result switch
        {
            MsBox.Avalonia.Enums.ButtonResult.Yes => 0,
            MsBox.Avalonia.Enums.ButtonResult.No => 1,
            _ => 2
        };
    }

    private static IReadOnlyList<FilePickerFileType>? ConvertFilters(IEnumerable<AbstractionsFilter>? filters)
    {
        if (filters == null) return null;

        return filters.Select(f => new FilePickerFileType(f.Name)
        {
            Patterns = f.Extensions.Select(e => e == "*" ? "*.*" : $"*.{e}").ToList()
        }).ToList();
    }
}

