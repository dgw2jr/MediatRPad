namespace MediatRPad.Abstractions.Services;

/// <summary>
/// Provides settings persistence and retrieval.
/// </summary>
public interface ISettingsService
{
    /// <summary>
    /// Gets a setting value.
    /// </summary>
    T? Get<T>(string key);

    /// <summary>
    /// Gets a setting value with a default.
    /// </summary>
    T Get<T>(string key, T defaultValue);

    /// <summary>
    /// Sets a setting value.
    /// </summary>
    void Set<T>(string key, T value);

    /// <summary>
    /// Removes a setting.
    /// </summary>
    void Remove(string key);

    /// <summary>
    /// Checks if a setting exists.
    /// </summary>
    bool Contains(string key);

    /// <summary>
    /// Saves all settings to disk.
    /// </summary>
    Task SaveAsync();

    /// <summary>
    /// Loads settings from disk.
    /// </summary>
    Task LoadAsync();

    /// <summary>
    /// Resets all settings to defaults.
    /// </summary>
    void ResetToDefaults();
}

