using Avalonia.Controls;
using Avalonia.Input;
using MediatRPad.Abstractions.Services;

namespace MediatRPad.Avalonia.Shell;

public partial class ShellView : Window
{
    public ShellView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Builds the menu bar from the provided menu view models.
    /// </summary>
    public void BuildMenus(IEnumerable<MenuViewModel> menus)
    {
        MainMenu.Items.Clear();

        foreach (var menuVm in menus.OrderBy(m => m.Order))
        {
            var menuItem = new MenuItem
            {
                Header = menuVm.Text
            };

            foreach (var itemVm in menuVm.Items.OrderBy(i => i.Order))
            {
                if (itemVm.IsSeparator)
                {
                    menuItem.Items.Add(new Separator());
                }
                else
                {
                    var subItem = new MenuItem
                    {
                        Header = itemVm.Text,
                        Command = itemVm.Command,
                        InputGesture = itemVm.InputGesture
                    };
                    menuItem.Items.Add(subItem);
                }
            }

            MainMenu.Items.Add(menuItem);
        }
    }
}

