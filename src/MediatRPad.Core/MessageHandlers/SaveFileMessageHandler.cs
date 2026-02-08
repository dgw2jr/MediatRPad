using MediatR;
using MediatRPad.Abstractions.Notifications;
using MediatRPad.Abstractions.Services;
using MediatRPad.Core.Messages;

namespace MediatRPad.Core.MessageHandlers;

/// <summary>
/// Handles the SaveFileMessage by saving the current document.
/// </summary>
public class SaveFileMessageHandler : IRequestHandler<SaveFileMessage>
{
    private readonly IDialogService _dialogService;
    private readonly IDocumentEditor _documentEditor;
    private readonly IMediator _mediator;
    private readonly IStatusBar _statusBar;

    private static readonly FileDialogFilter[] TextFileFilters =
    [
        new FileDialogFilter { Name = "Text Files", Extensions = ["txt", "text"] },
        new FileDialogFilter { Name = "All Files", Extensions = ["*"] }
    ];

    public SaveFileMessageHandler(
        IDialogService dialogService,
        IDocumentEditor documentEditor,
        IMediator mediator,
        IStatusBar statusBar)
    {
        _dialogService = dialogService;
        _documentEditor = documentEditor;
        _mediator = mediator;
        _statusBar = statusBar;
    }

    public async Task Handle(SaveFileMessage request, CancellationToken cancellationToken)
    {
        var filePath = _documentEditor.FilePath;
        
        // If no file path, use Save As
        if (string.IsNullOrEmpty(filePath))
        {
            filePath = await _dialogService.ShowSaveFileDialogAsync("Save File", null, TextFileFilters);
            
            if (string.IsNullOrEmpty(filePath))
            {
                return;
            }
        }

        await File.WriteAllTextAsync(filePath, _documentEditor.Text, cancellationToken);
        
        _documentEditor.FilePath = filePath;
        _documentEditor.MarkAsSaved();
        
        _statusBar.SetStatus($"Saved: {filePath}");

        await _mediator.Publish(new DocumentSavedNotification
        {
            FilePath = filePath
        }, cancellationToken);
    }
}

/// <summary>
/// Handles the SaveFileAsMessage by showing a save dialog and saving with a new name.
/// </summary>
public class SaveFileAsMessageHandler : IRequestHandler<SaveFileAsMessage>
{
    private readonly IDialogService _dialogService;
    private readonly IDocumentEditor _documentEditor;
    private readonly IMediator _mediator;
    private readonly IStatusBar _statusBar;

    private static readonly FileDialogFilter[] TextFileFilters =
    [
        new FileDialogFilter { Name = "Text Files", Extensions = ["txt", "text"] },
        new FileDialogFilter { Name = "All Files", Extensions = ["*"] }
    ];

    public SaveFileAsMessageHandler(
        IDialogService dialogService,
        IDocumentEditor documentEditor,
        IMediator mediator,
        IStatusBar statusBar)
    {
        _dialogService = dialogService;
        _documentEditor = documentEditor;
        _mediator = mediator;
        _statusBar = statusBar;
    }

    public async Task Handle(SaveFileAsMessage request, CancellationToken cancellationToken)
    {
        var currentFileName = Path.GetFileName(_documentEditor.FilePath);
        var filePath = await _dialogService.ShowSaveFileDialogAsync("Save File As", currentFileName, TextFileFilters);
        
        if (string.IsNullOrEmpty(filePath))
        {
            return;
        }

        await File.WriteAllTextAsync(filePath, _documentEditor.Text, cancellationToken);
        
        _documentEditor.FilePath = filePath;
        _documentEditor.MarkAsSaved();
        
        _statusBar.SetStatus($"Saved: {filePath}");

        await _mediator.Publish(new DocumentSavedNotification
        {
            FilePath = filePath
        }, cancellationToken);
    }
}

