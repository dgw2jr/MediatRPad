using MediatR;
using MediatRPad.Abstractions.Notifications;
using MediatRPad.Abstractions.Services;
using MediatRPad.Core.Messages;

namespace MediatRPad.Core.MessageHandlers;

/// <summary>
/// Handles the OpenFileMessage by showing an open file dialog and publishing a document opened notification.
/// </summary>
public class OpenFileMessageHandler : IRequestHandler<OpenFileMessage>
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

    public OpenFileMessageHandler(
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

    public async Task Handle(OpenFileMessage request, CancellationToken cancellationToken)
    {
        var filePath = await _dialogService.ShowOpenFileDialogAsync("Open File", TextFileFilters);
        
        if (string.IsNullOrEmpty(filePath))
        {
            return;
        }

        var content = await File.ReadAllTextAsync(filePath, cancellationToken);
        
        _documentEditor.Text = content;
        _documentEditor.FilePath = filePath;
        _documentEditor.MarkAsSaved();
        
        _statusBar.SetStatus(filePath);

        await _mediator.Publish(new DocumentOpenedNotification
        {
            FilePath = filePath,
            Content = content
        }, cancellationToken);
    }
}

