namespace MediatRPad.Abstractions.Contributions;

/// <summary>
/// Represents a plugin's settings contribution for the settings panel.
/// </summary>
public interface IPluginSettingsContribution
{
    /// <summary>
    /// The plugin ID this settings contribution belongs to.
    /// </summary>
    string PluginId { get; }

    /// <summary>
    /// Display name for the settings section.
    /// </summary>
    string DisplayName { get; }

    /// <summary>
    /// Factory function to create the settings view.
    /// </summary>
    Func<object> CreateView { get; }

    /// <summary>
    /// Factory function to create the settings view model.
    /// </summary>
    Func<object>? CreateViewModel { get; }
}

/// <summary>
/// Default implementation of IPluginSettingsContribution.
/// </summary>
public class PluginSettingsContribution : IPluginSettingsContribution
{
    public required string PluginId { get; init; }
    public required string DisplayName { get; init; }
    public required Func<object> CreateView { get; init; }
    public Func<object>? CreateViewModel { get; init; }
}

