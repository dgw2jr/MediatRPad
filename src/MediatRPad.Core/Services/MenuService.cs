using MediatRPad.Abstractions.Contributions;
using MediatRPad.Abstractions.Services;

namespace MediatRPad.Core.Services;

/// <summary>
/// Service that manages menu contributions and builds menu view models.
/// </summary>
public class MenuService : IMenuService
{
    private readonly List<IMenuContribution> _contributions = [];
    private readonly ILocalizer _localizer;
    private List<MenuViewModel>? _cachedMenus;

    public MenuService(ILocalizer localizer)
    {
        _localizer = localizer;
    }

    public void RegisterContribution(IMenuContribution contribution)
    {
        _contributions.Add(contribution);
        _cachedMenus = null; // Invalidate cache
    }

    public void RegisterContributions(IEnumerable<IMenuContribution> contributions)
    {
        _contributions.AddRange(contributions);
        _cachedMenus = null; // Invalidate cache
    }

    public IEnumerable<MenuViewModel> GetMenus()
    {
        if (_cachedMenus != null)
        {
            return _cachedMenus;
        }

        _cachedMenus = BuildMenus();
        return _cachedMenus;
    }

    public void Rebuild()
    {
        _contributions.Clear();
        _cachedMenus = null;
    }

    private List<MenuViewModel> BuildMenus()
    {
        // Group contributions by menu name
        var grouped = _contributions
            .GroupBy(c => c.MenuName)
            .OrderBy(g => GetMenuOrder(g.Key));

        var menus = new List<MenuViewModel>();

        foreach (var group in grouped)
        {
            var items = group
                .OrderBy(c => c.Order)
                .Select(c => new MenuItemViewModel
                {
                    Text = c.ItemText,
                    Command = c.Command,
                    Order = c.Order,
                    KeyboardShortcut = c.KeyboardShortcut,
                    IconKey = c.IconKey
                })
                .ToList();

            menus.Add(new MenuViewModel
            {
                Name = group.Key,
                Text = _localizer.Localize(group.Key),
                Order = GetMenuOrder(group.Key),
                Items = items
            });
        }

        return menus;
    }

    private static int GetMenuOrder(string menuName)
    {
        return menuName switch
        {
            MenuNames.File => MenuOrder.File,
            MenuNames.Edit => MenuOrder.Edit,
            MenuNames.View => MenuOrder.View,
            MenuNames.Help => MenuOrder.Help,
            _ => 500 // Default order for plugin menus
        };
    }
}

