using MediatR;
using MediatRPad.Abstractions.Services;
using MediatRPad.Core.Messages;

namespace MediatRPad.Core.MessageHandlers;

/// <summary>
/// Handles the NewFileMessage by clearing the document editor.
/// </summary>
public class NewFileMessageHandler : IRequestHandler<NewFileMessage>
{
    private readonly IDocumentEditor _documentEditor;
    private readonly IDialogService _dialogService;
    private readonly IStatusBar _statusBar;

    public NewFileMessageHandler(
        IDocumentEditor documentEditor,
        IDialogService dialogService,
        IStatusBar statusBar)
    {
        _documentEditor = documentEditor;
        _dialogService = dialogService;
        _statusBar = statusBar;
    }

    public async Task Handle(NewFileMessage request, CancellationToken cancellationToken)
    {
        if (_documentEditor.IsDirty)
        {
            var result = await _dialogService.ShowConfirmationAsync(
                "Unsaved Changes",
                "Do you want to save changes before creating a new file?");
            
            if (result)
            {
                // User wants to save - they should use Save command first
                return;
            }
        }

        _documentEditor.Clear();
        _documentEditor.FilePath = null;
        _statusBar.SetStatus("New file");
    }
}

