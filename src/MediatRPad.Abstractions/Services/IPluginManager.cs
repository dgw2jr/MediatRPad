namespace MediatRPad.Abstractions.Services;

/// <summary>
/// Provides plugin management functionality.
/// </summary>
public interface IPluginManager
{
    /// <summary>
    /// Gets all loaded plugins.
    /// </summary>
    IReadOnlyList<PluginInfo> Plugins { get; }

    /// <summary>
    /// Loads a plugin from the specified path.
    /// </summary>
    Task<PluginInfo> LoadPluginAsync(string path);

    /// <summary>
    /// Unloads a plugin by its ID.
    /// </summary>
    Task UnloadPluginAsync(string pluginId);

    /// <summary>
    /// Enables a plugin.
    /// </summary>
    Task EnablePluginAsync(string pluginId);

    /// <summary>
    /// Disables a plugin.
    /// </summary>
    Task DisablePluginAsync(string pluginId);

    /// <summary>
    /// Refreshes the plugin list by scanning the plugins directory.
    /// </summary>
    Task RefreshPluginsAsync();

    /// <summary>
    /// Gets the plugins directory path.
    /// </summary>
    string PluginsDirectory { get; }
}

/// <summary>
/// Information about a loaded plugin.
/// </summary>
public class PluginInfo
{
    /// <summary>
    /// Unique identifier for the plugin.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Display name of the plugin.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Description of the plugin.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// Version of the plugin.
    /// </summary>
    public required Version Version { get; init; }

    /// <summary>
    /// Path to the plugin assembly.
    /// </summary>
    public required string AssemblyPath { get; init; }

    /// <summary>
    /// Whether the plugin is currently enabled.
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// Whether the plugin is currently loaded.
    /// </summary>
    public bool IsLoaded { get; set; }

    /// <summary>
    /// Error message if the plugin failed to load.
    /// </summary>
    public string? ErrorMessage { get; set; }
}

