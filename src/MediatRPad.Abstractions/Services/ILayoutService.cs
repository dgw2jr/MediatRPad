namespace MediatRPad.Abstractions.Services;

/// <summary>
/// Provides layout management functionality.
/// </summary>
public interface ILayoutService
{
    /// <summary>
    /// Shows a panel by its ID.
    /// </summary>
    void ShowPanel(string panelId);

    /// <summary>
    /// Hides a panel by its ID.
    /// </summary>
    void HidePanel(string panelId);

    /// <summary>
    /// Toggles a panel's visibility.
    /// </summary>
    void TogglePanel(string panelId);

    /// <summary>
    /// Checks if a panel is currently visible.
    /// </summary>
    bool IsPanelVisible(string panelId);

    /// <summary>
    /// Gets all registered panel IDs.
    /// </summary>
    IEnumerable<string> GetPanelIds();

    /// <summary>
    /// Resets the layout to default.
    /// </summary>
    void ResetToDefault();
}

