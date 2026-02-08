using MediatR;
using MediatRPad.Abstractions.Notifications;
using MediatRPad.Abstractions.Services;

namespace MediatRPad.Avalonia.NotificationHandlers;

/// <summary>
/// Saves the layout when the application is closing.
/// </summary>
public class SaveLayoutOnApplicationClosingHandler : INotificationHandler<ApplicationClosingNotification>
{
    private readonly ILayoutPersistence _layoutPersistence;

    public SaveLayoutOnApplicationClosingHandler(ILayoutPersistence layoutPersistence)
    {
        _layoutPersistence = layoutPersistence;
    }

    public async Task Handle(ApplicationClosingNotification notification, CancellationToken cancellationToken)
    {
        await _layoutPersistence.SaveLayoutAsync();
    }
}

