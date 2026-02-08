using Autofac;
using Avalonia.Controls;
using MediatR;
using MediatRPad.Abstractions.Services;
using MediatRPad.Avalonia.Documents;
using MediatRPad.Avalonia.Panels;
using MediatRPad.Avalonia.Plugins;
using MediatRPad.Avalonia.Services;
using MediatRPad.Avalonia.Shell;
using MediatRPad.Core.Modules;

namespace MediatRPad.Avalonia.Modules;

/// <summary>
/// Autofac module for registering Avalonia-specific services.
/// </summary>
public class AvaloniaModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        // Register core module
        builder.RegisterModule<CoreModule>();

        // Register MediatR with all assemblies
        builder.RegisterModule(new MediatRModule(
            typeof(AvaloniaModule).Assembly,
            typeof(CoreModule).Assembly
        ));

        // Register document editor - single instance used by both UI and handlers
        builder.RegisterType<DocumentEditorViewModel>()
            .As<IDocumentEditor>()
            .AsSelf()
            .SingleInstance();

        // Register output panel
        builder.RegisterType<OutputPanelViewModel>()
            .AsSelf()
            .SingleInstance();

        // Register shell
        builder.RegisterType<ShellViewModel>()
            .AsSelf()
            .SingleInstance();

        builder.RegisterType<ShellView>()
            .AsSelf()
            .SingleInstance();

        // Register dialog service
        builder.Register<IDialogService>(ctx =>
        {
            var shellView = ctx.Resolve<ShellView>();
            return new AvaloniaDialogService(() => shellView);
        }).SingleInstance();

        // Register status bar
        builder.Register<IStatusBar>(ctx =>
        {
            var shellViewModel = ctx.Resolve<ShellViewModel>();
            return new AvaloniaStatusBar(() => shellViewModel);
        }).SingleInstance();

        // Register layout service (simplified - no dock framework)
        builder.RegisterType<AvaloniaLayoutService>()
            .As<ILayoutService>()
            .SingleInstance();

        // Register layout persistence (simplified - no dock framework)
        builder.RegisterType<LayoutPersistenceService>()
            .As<ILayoutPersistence>()
            .SingleInstance();

        // Register shared assembly registry for plugin isolation
        builder.RegisterType<SharedAssemblyRegistry>()
            .AsSelf()
            .SingleInstance();

        // Register plugin manager
        builder.Register<IPluginManager>(ctx =>
        {
            var mediator = ctx.Resolve<IMediator>();
            var settingsService = ctx.Resolve<ISettingsService>();
            var sharedRegistry = ctx.Resolve<SharedAssemblyRegistry>();
            return new PluginManager(mediator, settingsService, sharedRegistry);
        }).SingleInstance();
    }
}

