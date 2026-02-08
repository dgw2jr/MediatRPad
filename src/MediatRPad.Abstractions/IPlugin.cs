namespace MediatRPad.Abstractions;

/// <summary>
/// Represents a plugin that can be loaded into the application.
/// Plugins must implement this interface to be discovered and loaded.
/// </summary>
public interface IPlugin
{
    /// <summary>
    /// Unique identifier for the plugin.
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Display name of the plugin.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Description of what the plugin does.
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Version of the plugin.
    /// </summary>
    Version Version { get; }

    /// <summary>
    /// Called when the plugin is loaded to configure services and contributions.
    /// </summary>
    /// <param name="context">The plugin context providing access to registration APIs.</param>
    void Configure(IPluginContext context);

    /// <summary>
    /// Called when the plugin is being unloaded. Cleanup resources here.
    /// </summary>
    void Shutdown();
}

