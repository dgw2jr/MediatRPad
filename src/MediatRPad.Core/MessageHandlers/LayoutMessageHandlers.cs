using MediatR;
using MediatRPad.Abstractions.Services;
using MediatRPad.Core.Messages;

namespace MediatRPad.Core.MessageHandlers;

/// <summary>
/// Handles toggling panel visibility.
/// </summary>
public class TogglePanelMessageHandler : IRequestHandler<TogglePanelMessage>
{
    private readonly ILayoutService _layoutService;

    public TogglePanelMessageHandler(ILayoutService layoutService)
    {
        _layoutService = layoutService;
    }

    public Task Handle(TogglePanelMessage request, CancellationToken cancellationToken)
    {
        _layoutService.TogglePanel(request.PanelId);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Handles resetting layout to default.
/// </summary>
public class ResetLayoutMessageHandler : IRequestHandler<ResetLayoutMessage>
{
    private readonly ILayoutService _layoutService;

    public ResetLayoutMessageHandler(ILayoutService layoutService)
    {
        _layoutService = layoutService;
    }

    public Task Handle(ResetLayoutMessage request, CancellationToken cancellationToken)
    {
        _layoutService.ResetToDefault();
        return Task.CompletedTask;
    }
}

