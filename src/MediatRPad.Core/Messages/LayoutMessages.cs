using MediatR;

namespace MediatRPad.Core.Messages;

/// <summary>
/// Message to toggle a panel's visibility.
/// </summary>
public class TogglePanelMessage : IRequest
{
    public required string PanelId { get; init; }
}

/// <summary>
/// Message to reset the layout to default.
/// </summary>
public class ResetLayoutMessage : IRequest
{
}

