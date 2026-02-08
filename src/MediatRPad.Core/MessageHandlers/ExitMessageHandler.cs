using MediatR;
using MediatRPad.Abstractions.Notifications;
using MediatRPad.Abstractions.Services;
using MediatRPad.Core.Messages;

namespace MediatRPad.Core.MessageHandlers;

/// <summary>
/// Handles the ExitMessage by closing the application.
/// </summary>
public class ExitMessageHandler : IRequestHandler<ExitMessage>
{
    private readonly IMediator _mediator;
    private readonly IDocumentEditor _documentEditor;
    private readonly IDialogService _dialogService;

    public ExitMessageHandler(
        IMediator mediator,
        IDocumentEditor documentEditor,
        IDialogService dialogService)
    {
        _mediator = mediator;
        _documentEditor = documentEditor;
        _dialogService = dialogService;
    }

    public async Task Handle(ExitMessage request, CancellationToken cancellationToken)
    {
        if (_documentEditor.IsDirty)
        {
            var result = await _dialogService.ShowConfirmationAsync(
                "Unsaved Changes",
                "You have unsaved changes. Do you want to exit anyway?");
            
            if (!result)
            {
                return;
            }
        }

        var notification = new ApplicationClosingNotification();
        await _mediator.Publish(notification, cancellationToken);

        if (!notification.Cancel)
        {
            Environment.Exit(0);
        }
    }
}

