using System.Windows.Input;

namespace MediatRPad.Abstractions.Contributions;

/// <summary>
/// Represents a menu item contribution that can be added to the application menu.
/// </summary>
public interface IMenuContribution
{
    /// <summary>
    /// The name of the parent menu (e.g., "File", "Edit", "Help").
    /// If the menu doesn't exist, it will be created.
    /// </summary>
    string MenuName { get; }

    /// <summary>
    /// The text displayed for this menu item.
    /// </summary>
    string ItemText { get; }

    /// <summary>
    /// The order of this item within the menu. Lower values appear first.
    /// </summary>
    int Order { get; }

    /// <summary>
    /// The command to execute when the menu item is clicked.
    /// </summary>
    ICommand Command { get; }

    /// <summary>
    /// Optional keyboard shortcut (e.g., "Ctrl+O").
    /// </summary>
    string? KeyboardShortcut { get; }

    /// <summary>
    /// Optional icon resource key.
    /// </summary>
    string? IconKey { get; }
}

/// <summary>
/// Represents a top-level menu configuration.
/// </summary>
public interface IMenuConfiguration
{
    /// <summary>
    /// The unique name/identifier of this menu.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// The display text for this menu.
    /// </summary>
    string Text { get; }

    /// <summary>
    /// The order of this menu in the menu bar. Lower values appear first.
    /// </summary>
    int Order { get; }
}

/// <summary>
/// Default implementation of IMenuContribution.
/// </summary>
public class MenuContribution : IMenuContribution
{
    public required string MenuName { get; init; }
    public required string ItemText { get; init; }
    public int Order { get; init; }
    public required ICommand Command { get; init; }
    public string? KeyboardShortcut { get; init; }
    public string? IconKey { get; init; }
}

