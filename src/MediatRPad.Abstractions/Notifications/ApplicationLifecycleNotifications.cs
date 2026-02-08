using MediatR;

namespace MediatRPad.Abstractions.Notifications;

/// <summary>
/// Notification published when the application has started and is ready.
/// </summary>
public class ApplicationStartedNotification : INotification
{
}

/// <summary>
/// Notification published when the application is about to close.
/// </summary>
public class ApplicationClosingNotification : INotification
{
    /// <summary>
    /// Set to true to cancel the application close.
    /// </summary>
    public bool Cancel { get; set; }
}

