namespace MediatRPad.Abstractions.Services;

/// <summary>
/// Represents a document editor that can display and edit text content.
/// </summary>
public interface IDocumentEditor
{
    /// <summary>
    /// Gets or sets the text content of the document.
    /// </summary>
    string Text { get; set; }

    /// <summary>
    /// Gets or sets the file path associated with this document.
    /// </summary>
    string? FilePath { get; set; }

    /// <summary>
    /// Gets whether the document has unsaved changes.
    /// </summary>
    bool IsDirty { get; }

    /// <summary>
    /// Gets or sets whether the document is read-only.
    /// </summary>
    bool IsReadOnly { get; set; }

    /// <summary>
    /// Event raised when the text content changes.
    /// </summary>
    event EventHandler<TextChangedEventArgs>? TextChanged;

    /// <summary>
    /// Clears the document content.
    /// </summary>
    void Clear();

    /// <summary>
    /// Marks the document as saved (not dirty).
    /// </summary>
    void MarkAsSaved();
}

/// <summary>
/// Event arguments for text change events.
/// </summary>
public class TextChangedEventArgs : EventArgs
{
    public string OldText { get; }
    public string NewText { get; }

    public TextChangedEventArgs(string oldText, string newText)
    {
        OldText = oldText;
        NewText = newText;
    }
}

