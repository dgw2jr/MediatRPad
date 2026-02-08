namespace MediatRPad.Abstractions.Services;

/// <summary>
/// Provides dialog functionality abstracted from the UI framework.
/// </summary>
public interface IDialogService
{
    /// <summary>
    /// Shows an open file dialog and returns the selected file path.
    /// </summary>
    /// <param name="title">Dialog title.</param>
    /// <param name="filters">File filters (e.g., "Text Files|*.txt").</param>
    /// <returns>The selected file path, or null if cancelled.</returns>
    Task<string?> ShowOpenFileDialogAsync(string? title = null, IEnumerable<FileDialogFilter>? filters = null);

    /// <summary>
    /// Shows a save file dialog and returns the selected file path.
    /// </summary>
    /// <param name="title">Dialog title.</param>
    /// <param name="defaultFileName">Default file name.</param>
    /// <param name="filters">File filters.</param>
    /// <returns>The selected file path, or null if cancelled.</returns>
    Task<string?> ShowSaveFileDialogAsync(string? title = null, string? defaultFileName = null, IEnumerable<FileDialogFilter>? filters = null);

    /// <summary>
    /// Shows an information message box.
    /// </summary>
    Task ShowMessageAsync(string title, string message);

    /// <summary>
    /// Shows a confirmation dialog.
    /// </summary>
    /// <returns>True if confirmed, false otherwise.</returns>
    Task<bool> ShowConfirmationAsync(string title, string message);

    /// <summary>
    /// Shows a dialog with custom buttons.
    /// </summary>
    /// <returns>The index of the clicked button.</returns>
    Task<int> ShowDialogAsync(string title, string message, params string[] buttons);
}

/// <summary>
/// Represents a file dialog filter.
/// </summary>
public class FileDialogFilter
{
    /// <summary>
    /// Display name for the filter (e.g., "Text Files").
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// File extensions (e.g., ["txt", "text"]).
    /// </summary>
    public required IReadOnlyList<string> Extensions { get; init; }
}

