using Autofac;
using MediatR;
using MediatRPad.Abstractions.Services;
using MediatRPad.Core.Services;

namespace MediatRPad.Core.Modules;

/// <summary>
/// Autofac module that registers MediatR handlers and core services from the Core assembly.
/// </summary>
public class CoreModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        var assembly = typeof(CoreModule).Assembly;

        // Register all request handlers
        builder.RegisterAssemblyTypes(assembly)
            .AsClosedTypesOf(typeof(IRequestHandler<>))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(assembly)
            .AsClosedTypesOf(typeof(IRequestHandler<,>))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();

        // Register all notification handlers
        builder.RegisterAssemblyTypes(assembly)
            .AsClosedTypesOf(typeof(INotificationHandler<>))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();

        // Register core services
        builder.RegisterType<MenuService>()
            .As<IMenuService>()
            .SingleInstance();

        builder.RegisterType<SettingsService>()
            .As<ISettingsService>()
            .SingleInstance();

        builder.RegisterType<DictionaryLocalizer>()
            .As<ILocalizer>()
            .SingleInstance();

        builder.RegisterType<CoreMenuContributionProvider>()
            .AsSelf()
            .SingleInstance();
    }
}


