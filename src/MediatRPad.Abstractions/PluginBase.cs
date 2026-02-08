using MediatRPad.Abstractions.Contributions;

namespace MediatRPad.Abstractions;

/// <summary>
/// Base class for plugins that provides common functionality.
/// </summary>
public abstract class PluginBase : IPlugin
{
    public abstract string Id { get; }
    public abstract string Name { get; }
    public abstract string Description { get; }
    public abstract Version Version { get; }

    /// <summary>
    /// Called when the plugin is loaded to configure services and contributions.
    /// Override this to add your plugin's contributions.
    /// </summary>
    public virtual void Configure(IPluginContext context)
    {
        // Register menu contributions
        foreach (var menu in GetMenuContributions(context))
        {
            context.AddMenuContribution(menu);
        }

        // Register panel contributions
        foreach (var panel in GetPanelContributions(context))
        {
            context.AddPanelContribution(panel);
        }

        // Register settings contribution if available
        var settings = GetSettingsContribution(context);
        if (settings != null)
        {
            context.AddSettingsContribution(settings);
        }

        // Register MediatR handlers
        var handlerTypes = GetHandlerTypes();
        if (handlerTypes.Any())
        {
            context.RegisterHandlers(handlerTypes);
        }
    }

    /// <summary>
    /// Override to provide menu contributions.
    /// </summary>
    protected virtual IEnumerable<IMenuContribution> GetMenuContributions(IPluginContext context)
    {
        yield break;
    }

    /// <summary>
    /// Override to provide panel contributions.
    /// </summary>
    protected virtual IEnumerable<IPanelContribution> GetPanelContributions(IPluginContext context)
    {
        yield break;
    }

    /// <summary>
    /// Override to provide a settings contribution.
    /// </summary>
    protected virtual IPluginSettingsContribution? GetSettingsContribution(IPluginContext context)
    {
        return null;
    }

    /// <summary>
    /// Override to provide MediatR handler types from your plugin.
    /// </summary>
    protected virtual IEnumerable<Type> GetHandlerTypes()
    {
        yield break;
    }

    /// <summary>
    /// Called when the plugin is being unloaded.
    /// Override to clean up resources.
    /// </summary>
    public virtual void Shutdown()
    {
    }
}

