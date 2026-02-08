namespace MediatRPad.Abstractions.Contributions;

/// <summary>
/// Represents a panel contribution that can be docked in the application layout.
/// </summary>
public interface IPanelContribution
{
    /// <summary>
    /// Unique identifier for this panel.
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Display title for the panel.
    /// </summary>
    string Title { get; }

    /// <summary>
    /// The preferred dock region for this panel.
    /// </summary>
    DockRegion PreferredRegion { get; }

    /// <summary>
    /// Factory function to create the panel's view.
    /// Returns an object that will be used as the panel content (typically a Control/UserControl).
    /// </summary>
    Func<object> CreateView { get; }

    /// <summary>
    /// Factory function to create the panel's view model (optional).
    /// </summary>
    Func<object>? CreateViewModel { get; }

    /// <summary>
    /// Whether the panel should be visible by default.
    /// </summary>
    bool IsVisibleByDefault { get; }

    /// <summary>
    /// Order within the dock region. Lower values appear first.
    /// </summary>
    int Order { get; }
}

/// <summary>
/// Default implementation of IPanelContribution.
/// </summary>
public class PanelContribution : IPanelContribution
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public DockRegion PreferredRegion { get; init; } = DockRegion.Bottom;
    public required Func<object> CreateView { get; init; }
    public Func<object>? CreateViewModel { get; init; }
    public bool IsVisibleByDefault { get; init; } = true;
    public int Order { get; init; }
}

