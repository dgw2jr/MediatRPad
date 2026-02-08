using Avalonia.Input;
using MediatRPad.Abstractions.Contributions;

namespace MediatRPad.Abstractions.Services;

/// <summary>
/// Provides menu management functionality.
/// </summary>
public interface IMenuService
{
    /// <summary>
    /// Registers a menu contribution.
    /// </summary>
    void RegisterContribution(IMenuContribution contribution);

    /// <summary>
    /// Registers multiple menu contributions.
    /// </summary>
    void RegisterContributions(IEnumerable<IMenuContribution> contributions);

    /// <summary>
    /// Gets all registered menu configurations (top-level menus).
    /// </summary>
    IEnumerable<MenuViewModel> GetMenus();

    /// <summary>
    /// Rebuilds the menu structure from all contributions.
    /// </summary>
    void Rebuild();
}

/// <summary>
/// View model representing a top-level menu.
/// </summary>
public class MenuViewModel
{
    /// <summary>
    /// The name/identifier of the menu.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The display text for the menu.
    /// </summary>
    public required string Text { get; init; }

    /// <summary>
    /// The order of this menu in the menu bar.
    /// </summary>
    public int Order { get; init; }

    /// <summary>
    /// The menu items within this menu.
    /// </summary>
    public IReadOnlyList<MenuItemViewModel> Items { get; init; } = [];
}

/// <summary>
/// View model representing a menu item.
/// </summary>
public class MenuItemViewModel
{
    /// <summary>
    /// The display text for the menu item.
    /// </summary>
    public required string Text { get; init; }

    /// <summary>
    /// The command to execute.
    /// </summary>
    public required System.Windows.Input.ICommand Command { get; init; }

    /// <summary>
    /// The order of this item within the menu.
    /// </summary>
    public int Order { get; init; }

    /// <summary>
    /// Optional keyboard shortcut string (e.g., "Ctrl+O").
    /// </summary>
    public string? KeyboardShortcut { get; init; }

    /// <summary>
    /// Parsed keyboard gesture for Avalonia binding.
    /// </summary>
    public KeyGesture? InputGesture => KeyboardShortcut != null 
        ? KeyGesture.Parse(KeyboardShortcut) 
        : null;

    /// <summary>
    /// Optional icon key.
    /// </summary>
    public string? IconKey { get; init; }

    /// <summary>
    /// Whether this is a separator.
    /// </summary>
    public bool IsSeparator { get; init; }
}

