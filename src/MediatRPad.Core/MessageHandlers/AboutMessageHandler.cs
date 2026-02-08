using MediatR;
using MediatRPad.Abstractions.Services;
using MediatRPad.Core.Messages;

namespace MediatRPad.Core.MessageHandlers;

/// <summary>
/// Handles the AboutMessage by showing an about dialog.
/// </summary>
public class AboutMessageHandler : IRequestHandler<AboutMessage>
{
    private readonly IDialogService _dialogService;
    private readonly ILocalizer _localizer;

    public AboutMessageHandler(IDialogService dialogService, ILocalizer localizer)
    {
        _dialogService = dialogService;
        _localizer = localizer;
    }

    public async Task Handle(AboutMessage request, CancellationToken cancellationToken)
    {
        var title = _localizer.Localize("About");
        var message = _localizer.Localize("AboutText");
        
        await _dialogService.ShowMessageAsync(title, message);
    }
}

