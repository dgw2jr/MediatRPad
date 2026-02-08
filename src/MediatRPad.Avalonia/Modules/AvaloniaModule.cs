using Autofac;
using Avalonia.Controls;
using MediatR;
using MediatRPad.Abstractions.Services;
using MediatRPad.Avalonia.Documents;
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

        // Register shell
        builder.RegisterType<ShellViewModel>()
            .AsSelf()
            .SingleInstance();

        builder.RegisterType<ShellView>()
            .AsSelf()
            .SingleInstance();

        builder.RegisterType<DockFactory>()
            .AsSelf()
            .SingleInstance();

        // Register document editor as IDocumentEditor
        builder.RegisterType<DocumentEditorViewModel>()
            .As<IDocumentEditor>()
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
    }
}

