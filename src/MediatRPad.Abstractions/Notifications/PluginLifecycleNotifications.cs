using MediatR;

namespace MediatRPad.Abstractions.Notifications;

/// <summary>
/// Notification published when a plugin has been loaded.
/// </summary>
public class PluginLoadedNotification : INotification
{
    public required string PluginId { get; init; }
    public required string PluginName { get; init; }
    public required Version PluginVersion { get; init; }
}

/// <summary>
/// Notification published when a plugin has been unloaded.
/// </summary>
public class PluginUnloadedNotification : INotification
{
    public required string PluginId { get; init; }
}

/// <summary>
/// Notification published when a plugin has been enabled.
/// </summary>
public class PluginEnabledNotification : INotification
{
    public required string PluginId { get; init; }
}

/// <summary>
/// Notification published when a plugin has been disabled.
/// </summary>
public class PluginDisabledNotification : INotification
{
    public required string PluginId { get; init; }
}

