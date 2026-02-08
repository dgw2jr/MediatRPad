using MediatR;
using MediatRPad.Abstractions.Notifications;

namespace MediatRPad.Avalonia.NotificationHandlers;

/// <summary>
/// Logs application lifecycle events.
/// </summary>
public class ApplicationLifecycleLogger : 
    INotificationHandler<ApplicationStartedNotification>,
    INotificationHandler<ApplicationClosingNotification>
{
    public Task Handle(ApplicationStartedNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Application started");
        return Task.CompletedTask;
    }

    public Task Handle(ApplicationClosingNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Application closing");
        return Task.CompletedTask;
    }
}

/// <summary>
/// Logs plugin lifecycle events.
/// </summary>
public class PluginLifecycleLogger :
    INotificationHandler<PluginLoadedNotification>,
    INotificationHandler<PluginUnloadedNotification>,
    INotificationHandler<PluginEnabledNotification>,
    INotificationHandler<PluginDisabledNotification>
{
    public Task Handle(PluginLoadedNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Plugin loaded: {notification.PluginName} v{notification.PluginVersion}");
        return Task.CompletedTask;
    }

    public Task Handle(PluginUnloadedNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Plugin unloaded: {notification.PluginId}");
        return Task.CompletedTask;
    }

    public Task Handle(PluginEnabledNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Plugin enabled: {notification.PluginId}");
        return Task.CompletedTask;
    }

    public Task Handle(PluginDisabledNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Plugin disabled: {notification.PluginId}");
        return Task.CompletedTask;
    }
}

/// <summary>
/// Logs document lifecycle events.
/// </summary>
public class DocumentLifecycleLogger :
    INotificationHandler<DocumentOpenedNotification>,
    INotificationHandler<DocumentSavedNotification>
{
    public Task Handle(DocumentOpenedNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Document opened: {notification.FilePath}");
        return Task.CompletedTask;
    }

    public Task Handle(DocumentSavedNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Document saved: {notification.FilePath}");
        return Task.CompletedTask;
    }
}

