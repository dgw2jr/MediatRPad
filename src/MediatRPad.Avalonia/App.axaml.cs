using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Autofac;
using Avalonia.Markup.Xaml;
using MediatR;
using MediatRPad.Abstractions.Notifications;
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
            // Load plugins synchronously
            var pluginManager = (MediatRPad.Avalonia.Plugins.PluginManager)_scope.Resolve<IPluginManager>();
            pluginManager.RefreshPluginsAsync().GetAwaiter().GetResult();
            // Register plugin menu contributions
            menuService.RegisterContributions(pluginManager.GetAllMenuContributions());
            // Build the menus in the shell view
            shellView.BuildMenus(menuService.GetMenus());
            shellView.DataContext = shellViewModel;
            desktop.MainWindow = shellView;
            var layoutPersistence = _scope.Resolve<ILayoutPersistence>();
            desktop.ShutdownRequested += (_, e) =>
            {
                layoutPersistence.SaveLayoutAsync().GetAwaiter().GetResult();
                _scope?.Dispose();
                _container?.Dispose();
            };
        }
        base.OnFrameworkInitializationCompleted();
    }
    private void DisableAvaloniaDataAnnotationValidation()
    {
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}
