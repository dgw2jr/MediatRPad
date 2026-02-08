using MediatRPad.Abstractions.Contributions;
using MediatRPad.Abstractions.Services;

namespace MediatRPad.Abstractions;

/// <summary>
/// Context provided to plugins during configuration.
/// Allows plugins to register their contributions and access host services.
/// </summary>
public interface IPluginContext
{
    /// <summary>
    /// Register a menu contribution.
    /// </summary>
    void AddMenuContribution(IMenuContribution contribution);

    /// <summary>
    /// Register a panel contribution.
    /// </summary>
    void AddPanelContribution(IPanelContribution contribution);

    /// <summary>
    /// Register a settings view for plugin configuration.
    /// </summary>
    void AddSettingsContribution(IPluginSettingsContribution contribution);

    /// <summary>
    /// Get a service from the host application.
    /// </summary>
    T? GetService<T>() where T : class;

    /// <summary>
    /// Get a required service from the host application. Throws if not found.
    /// </summary>
    T GetRequiredService<T>() where T : class;

    /// <summary>
    /// Register a MediatR handler type from the plugin.
    /// </summary>
    void RegisterHandler(Type handlerType);

    /// <summary>
    /// Register multiple MediatR handler types from the plugin.
    /// </summary>
    void RegisterHandlers(IEnumerable<Type> handlerTypes);
}

