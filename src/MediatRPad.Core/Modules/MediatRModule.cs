using System.Reflection;
using Autofac;
using MediatR;

namespace MediatRPad.Core.Modules;

/// <summary>
/// Autofac module that configures MediatR.
/// </summary>
public class MediatRModule : Autofac.Module
{
    private readonly Assembly[] _assemblies;

    public MediatRModule(params Assembly[] assemblies)
    {
        _assemblies = assemblies;
    }

    protected override void Load(ContainerBuilder builder)
    {
        // Register MediatR using Autofac's service provider wrapper
        builder.Register<IMediator>(ctx =>
        {
            var context = ctx.Resolve<IComponentContext>();
            var serviceProvider = new AutofacServiceProvider(context);
            return new Mediator(serviceProvider);
        }).InstancePerLifetimeScope();

        // Register handlers from provided assemblies
        foreach (var assembly in _assemblies)
        {
            builder.RegisterAssemblyTypes(assembly)
                .AsClosedTypesOf(typeof(IRequestHandler<>))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            builder.RegisterAssemblyTypes(assembly)
                .AsClosedTypesOf(typeof(IRequestHandler<,>))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            builder.RegisterAssemblyTypes(assembly)
                .AsClosedTypesOf(typeof(INotificationHandler<>))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            builder.RegisterAssemblyTypes(assembly)
                .AsClosedTypesOf(typeof(IPipelineBehavior<,>))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();
        }
    }
}

/// <summary>
/// Adapter for Autofac IComponentContext to IServiceProvider.
/// </summary>
internal class AutofacServiceProvider : IServiceProvider
{
    private readonly IComponentContext _context;

    public AutofacServiceProvider(IComponentContext context)
    {
        _context = context;
    }

    public object? GetService(Type serviceType)
    {
        return _context.TryResolve(serviceType, out var service) ? service : null;
    }
}


