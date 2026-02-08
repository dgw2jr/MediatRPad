using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.Mvvm.Controls;
using MediatRPad.Abstractions.Services;

namespace MediatRPad.Avalonia.Shell;

/// <summary>
/// Main shell view model that hosts the dock layout and menus.
/// </summary>
public partial class ShellViewModel : ObservableObject
{
    private readonly DockFactory _factory;
    private IRootDock? _layout;

    public IRootDock? Layout
    {
        get => _layout;
        set => SetProperty(ref _layout, value);
    }

    [ObservableProperty]
    private ObservableCollection<MenuViewModel> _menus = new();

    [ObservableProperty]
    private string _statusText = "Ready";

    [ObservableProperty]
    private string _title = "MediatRPad";

    public ShellViewModel()
    {
        _factory = new DockFactory();
        Layout = _factory.CreateLayout();
        _factory.InitLayout(Layout);
    }

    public ShellViewModel(IMenuService menuService) : this()
    {
        // Load menus from the menu service
        foreach (var menu in menuService.GetMenus())
        {
            Menus.Add(menu);
        }
    }

    public void SetStatus(string status)
    {
        StatusText = status;
    }
}

