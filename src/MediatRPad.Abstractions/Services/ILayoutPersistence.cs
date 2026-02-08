namespace MediatRPad.Abstractions.Services;

/// <summary>
/// Provides layout persistence functionality.
/// </summary>
public interface ILayoutPersistence
{
    /// <summary>
    /// Saves the current layout to storage.
    /// </summary>
    Task SaveLayoutAsync();

    /// <summary>
    /// Loads the layout from storage.
    /// </summary>
    /// <returns>True if layout was loaded, false if using defaults.</returns>
    Task<bool> LoadLayoutAsync();

    /// <summary>
    /// Resets the layout to default and clears saved layout.
    /// </summary>
    Task ResetToDefaultAsync();

    /// <summary>
    /// Gets whether a saved layout exists.
    /// </summary>
    bool HasSavedLayout { get; }
}

