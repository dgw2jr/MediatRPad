using MediatR;

namespace MediatRPad.Abstractions.Notifications;

/// <summary>
/// Notification published when a document has been opened.
/// </summary>
public class DocumentOpenedNotification : INotification
{
    /// <summary>
    /// The file path of the opened document.
    /// </summary>
    public required string FilePath { get; init; }

    /// <summary>
    /// The content of the document.
    /// </summary>
    public required string Content { get; init; }
}

/// <summary>
/// Notification published when a document has been saved.
/// </summary>
public class DocumentSavedNotification : INotification
{
    /// <summary>
    /// The file path where the document was saved.
    /// </summary>
    public required string FilePath { get; init; }
}

/// <summary>
/// Notification published when a document has been closed.
/// </summary>
public class DocumentClosedNotification : INotification
{
    /// <summary>
    /// The file path of the closed document.
    /// </summary>
    public string? FilePath { get; init; }
}

/// <summary>
/// Notification published when the document content has changed.
/// </summary>
public class DocumentContentChangedNotification : INotification
{
    /// <summary>
    /// The new content of the document.
    /// </summary>
    public required string Content { get; init; }

    /// <summary>
    /// The file path of the document (if saved).
    /// </summary>
    public string? FilePath { get; init; }
}

