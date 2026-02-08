using MediatR;
using MediatRPad.Abstractions.Notifications;
using MediatRPad.Abstractions.Services;
using MediatRPad.Avalonia.Plugins;
using MediatRPad.Avalonia.Shell;
using MediatRPad.Core;

namespace MediatRPad.Avalonia.NotificationHandlers;

/// <summary>
/// Rebuilds menus when plugins are enabled or disabled.
/// </summary>
public class RebuildMenusOnPluginChangeHandler :
    INotificationHandler<PluginEnabledNotification>,
    INotificationHandler<PluginDisabledNotification>
{
    private readonly IMenuService _menuService;
    private readonly IPluginManager _pluginManager;
    private readonly CoreMenuContributionProvider _coreMenuProvider;
    private readonly ShellView _shellView;

    public RebuildMenusOnPluginChangeHandler(
        IMenuService menuService,
        IPluginManager pluginManager,
        CoreMenuContributionProvider coreMenuProvider,
        ShellView shellView)
    {
        _menuService = menuService;
        _pluginManager = pluginManager;
        _coreMenuProvider = coreMenuProvider;
        _shellView = shellView;
    }

    public Task Handle(PluginEnabledNotification notification, CancellationToken cancellationToken)
    {
        RebuildMenus();
        return Task.CompletedTask;
    }

    public Task Handle(PluginDisabledNotification notification, CancellationToken cancellationToken)
    {
        RebuildMenus();
        return Task.CompletedTask;
    }

    private void RebuildMenus()
    {
        // Clear and rebuild menu contributions
        _menuService.Rebuild();
        
        // Register core menu contributions
        _menuService.RegisterContributions(_coreMenuProvider.GetContributions());
        
        // Register plugin menu contributions
        if (_pluginManager is PluginManager pm)
        {
            _menuService.RegisterContributions(pm.GetAllMenuContributions());
        }
        
        // Rebuild the menus in the shell view
        _shellView.BuildMenus(_menuService.GetMenus());
    }
}

