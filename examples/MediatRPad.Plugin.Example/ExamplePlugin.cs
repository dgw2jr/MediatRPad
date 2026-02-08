using System.Windows.Input;
using MediatRPad.Abstractions;
using MediatRPad.Abstractions.Contributions;

namespace MediatRPad.Plugin.Example;

/// <summary>
/// Example plugin demonstrating the plugin system.
/// </summary>
public class ExamplePlugin : PluginBase
{
    public override string Id => "MediatRPad.Plugin.Example";
    public override string Name => "Example Plugin";
    public override string Description => "A simple example plugin that adds a greeting menu item.";
    public override Version Version => new(1, 0, 0);

    protected override IEnumerable<IMenuContribution> GetMenuContributions(IPluginContext context)
    {
        yield return new MenuContribution
        {
            MenuName = "Help",
            ItemText = "Say Hello",
            Order = 100,
            Command = new HelloCommand()
        };

        yield return new MenuContribution
        {
            MenuName = "Example",
            ItemText = "Example Action",
            Order = 0,
            Command = new ExampleActionCommand()
        };
    }

    protected override IEnumerable<IPanelContribution> GetPanelContributions(IPluginContext context)
    {
        // Example: Add a simple panel contribution
        // In a real plugin, you'd create an Avalonia UserControl here
        yield break;
    }
}

/// <summary>
/// Simple command that shows a greeting.
/// </summary>
public class HelloCommand : ICommand
{
    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        Console.WriteLine("Hello from Example Plugin!");
    }

    public event EventHandler? CanExecuteChanged;
}

/// <summary>
/// Another example command.
/// </summary>
public class ExampleActionCommand : ICommand
{
    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        Console.WriteLine("Example action executed!");
    }

    public event EventHandler? CanExecuteChanged;
}

