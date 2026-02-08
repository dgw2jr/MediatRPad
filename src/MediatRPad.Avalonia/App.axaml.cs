using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Autofac;
using Avalonia.Markup.Xaml;
using MediatRPad.Abstractions.Services;
using MediatRPad.Avalonia.Modules;
using MediatRPad.Avalonia.Shell;
using MediatRPad.Core;

namespace MediatRPad.Avalonia;

public partial class App : Application
{
    private IContainer? _container;
    private ILifetimeScope? _scope;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
            DisableAvaloniaDataAnnotationValidation();

            // Build the DI container
            var builder = new ContainerBuilder();
            builder.RegisterModule<AvaloniaModule>();
            _container = builder.Build();
            _scope = _container.BeginLifetimeScope();

            // Get the shell view and view model
            var shellView = _scope.Resolve<ShellView>();
            var shellViewModel = _scope.Resolve<ShellViewModel>();

            // Register core menu contributions
            var menuService = _scope.Resolve<IMenuService>();
            var menuProvider = _scope.Resolve<CoreMenuContributionProvider>();
            menuService.RegisterContributions(menuProvider.GetContributions());

            // Update the view model with menus
            foreach (var menu in menuService.GetMenus())
            {
                shellViewModel.Menus.Add(menu);
            }

            shellView.DataContext = shellViewModel;
            desktop.MainWindow = shellView;

            desktop.ShutdownRequested += (_, _) =>
            {
                _scope?.Dispose();
                _container?.Dispose();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}