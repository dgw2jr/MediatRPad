namespace MediatRPad.Abstractions.Services;

/// <summary>
/// Provides localization functionality.
/// </summary>
public interface ILocalizer
{
    /// <summary>
    /// Gets a localized string by key.
    /// </summary>
    /// <param name="key">The resource key.</param>
    /// <returns>The localized string, or the key if not found.</returns>
    string Localize(string key);

    /// <summary>
    /// Gets a localized string with format arguments.
    /// </summary>
    string Localize(string key, params object[] args);

    /// <summary>
    /// Gets the current culture code (e.g., "en-US").
    /// </summary>
    string CurrentCulture { get; }

    /// <summary>
    /// Changes the current culture.
    /// </summary>
    void SetCulture(string cultureCode);
}

