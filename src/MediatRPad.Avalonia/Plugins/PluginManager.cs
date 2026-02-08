using System.Reflection;
using MediatR;
using MediatRPad.Abstractions;
using MediatRPad.Abstractions.Contributions;
using MediatRPad.Abstractions.Notifications;
using MediatRPad.Abstractions.Services;

namespace MediatRPad.Avalonia.Plugins;

/// <summary>
/// Manages plugin loading, unloading, and lifecycle.
/// </summary>
public class PluginManager : IPluginManager
{
    private readonly string _pluginsDirectory;
    private readonly SharedAssemblyRegistry _sharedRegistry;
    private readonly IMediator _mediator;
    private readonly ISettingsService _settingsService;
    private readonly List<LoadedPlugin> _loadedPlugins = new();
    private readonly object _lock = new();

    private const string EnabledPluginsKey = "EnabledPlugins";

    public PluginManager(
        IMediator mediator,
        ISettingsService settingsService,
        SharedAssemblyRegistry sharedRegistry,
        string? pluginsDirectory = null)
    {
        _mediator = mediator;
        _settingsService = settingsService;
        _sharedRegistry = sharedRegistry;
        _pluginsDirectory = pluginsDirectory ?? GetDefaultPluginsDirectory();
        
        Directory.CreateDirectory(_pluginsDirectory);
    }

    private static string GetDefaultPluginsDirectory()
    {
        var baseDir = AppContext.BaseDirectory;
        return Path.Combine(baseDir, "plugins");
    }

    public string PluginsDirectory => _pluginsDirectory;

    public IReadOnlyList<PluginInfo> Plugins
    {
        get
        {
            lock (_lock)
            {
                return _loadedPlugins.Select(p => p.Info).ToList();
            }
        }
    }

    public async Task<PluginInfo> LoadPluginAsync(string path)
    {
        var pluginInfo = new PluginInfo
        {
            Id = Path.GetFileNameWithoutExtension(path),
            Name = Path.GetFileNameWithoutExtension(path),
            Description = "Loading...",
            Version = new Version(1, 0, 0),
            AssemblyPath = path,
            IsEnabled = false,
            IsLoaded = false
        };

        try
        {
            // Create a new load context for this plugin
            var loadContext = new PluginLoadContext(path, _sharedRegistry);
            
            // Load the plugin assembly
            var assembly = loadContext.LoadFromAssemblyPath(path);
            
            // Find the IPlugin implementation
            var pluginType = assembly.GetTypes()
                .FirstOrDefault(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsAbstract);

            if (pluginType == null)
            {
                throw new InvalidOperationException($"No IPlugin implementation found in {path}");
            }

            // Create the plugin instance
            var plugin = (IPlugin)Activator.CreateInstance(pluginType)!;
            
            // Update plugin info from the plugin itself
            pluginInfo.Id = plugin.Id;
            pluginInfo.Name = plugin.Name;
            pluginInfo.Description = plugin.Description;
            pluginInfo.Version = plugin.Version;
            pluginInfo.IsLoaded = true;

            // Check if this plugin should be enabled
            var enabledPlugins = _settingsService.Get<List<string>>(EnabledPluginsKey) ?? new List<string>();
            pluginInfo.IsEnabled = enabledPlugins.Contains(plugin.Id);

            var loadedPlugin = new LoadedPlugin
            {
                Info = pluginInfo,
                Plugin = plugin,
                LoadContext = loadContext,
                Assembly = assembly
            };

            lock (_lock)
            {
                _loadedPlugins.Add(loadedPlugin);
            }

            // Publish notification
            await _mediator.Publish(new PluginLoadedNotification
            {
                PluginId = plugin.Id,
                PluginName = plugin.Name,
                PluginVersion = plugin.Version
            });

            // Always configure the plugin to collect its contributions
            // IsEnabled only controls whether contributions are returned in GetAllMenuContributions()
            await ConfigurePluginAsync(loadedPlugin);
        }
        catch (Exception ex)
        {
            pluginInfo.ErrorMessage = ex.Message;
            pluginInfo.IsLoaded = false;
        }

        return pluginInfo;
    }

    public async Task UnloadPluginAsync(string pluginId)
    {
        LoadedPlugin? loadedPlugin;
        
        lock (_lock)
        {
            loadedPlugin = _loadedPlugins.FirstOrDefault(p => p.Info.Id == pluginId);
            if (loadedPlugin == null)
            {
                return;
            }
            _loadedPlugins.Remove(loadedPlugin);
        }

        try
        {
            // Shutdown the plugin
            loadedPlugin.Plugin.Shutdown();

            // Unload the context (this will unload the assemblies)
            loadedPlugin.LoadContext.Unload();

            // Publish notification
            await _mediator.Publish(new PluginUnloadedNotification
            {
                PluginId = pluginId
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error unloading plugin {pluginId}: {ex.Message}");
        }
    }

    public async Task EnablePluginAsync(string pluginId)
    {
        LoadedPlugin? loadedPlugin;
        
        lock (_lock)
        {
            loadedPlugin = _loadedPlugins.FirstOrDefault(p => p.Info.Id == pluginId);
        }

        if (loadedPlugin == null || loadedPlugin.Info.IsEnabled)
        {
            return;
        }

        // Plugin is already configured during load, just mark as enabled
        loadedPlugin.Info.IsEnabled = true;

        // Save enabled state
        var enabledPlugins = _settingsService.Get<List<string>>(EnabledPluginsKey) ?? new List<string>();
        if (!enabledPlugins.Contains(pluginId))
        {
            enabledPlugins.Add(pluginId);
            _settingsService.Set(EnabledPluginsKey, enabledPlugins);
            await _settingsService.SaveAsync();
        }

        await _mediator.Publish(new PluginEnabledNotification { PluginId = pluginId });
    }

    public async Task DisablePluginAsync(string pluginId)
    {
        LoadedPlugin? loadedPlugin;
        
        lock (_lock)
        {
            loadedPlugin = _loadedPlugins.FirstOrDefault(p => p.Info.Id == pluginId);
        }

        if (loadedPlugin == null || !loadedPlugin.Info.IsEnabled)
        {
            return;
        }

        loadedPlugin.Info.IsEnabled = false;

        // Save disabled state
        var enabledPlugins = _settingsService.Get<List<string>>(EnabledPluginsKey) ?? new List<string>();
        enabledPlugins.Remove(pluginId);
        _settingsService.Set(EnabledPluginsKey, enabledPlugins);
        await _settingsService.SaveAsync();

        await _mediator.Publish(new PluginDisabledNotification { PluginId = pluginId });

        // Note: Full disable would require unloading and reloading without configuring
        // For now, disabled plugins just won't be configured on next app start
    }

    public async Task RefreshPluginsAsync()
    {
        if (!Directory.Exists(_pluginsDirectory))
        {
            return;
        }

        // Find all plugin DLLs in the plugins directory
        var pluginFiles = Directory.GetFiles(_pluginsDirectory, "*.dll", SearchOption.AllDirectories)
            .Where(f => !f.Contains("/ref/") && !f.Contains("\\ref\\")) // Skip reference assemblies
            .ToList();

        foreach (var pluginFile in pluginFiles)
        {
            // Check if this plugin is already loaded
            var fileName = Path.GetFileNameWithoutExtension(pluginFile);
            bool alreadyLoaded;
            
            lock (_lock)
            {
                alreadyLoaded = _loadedPlugins.Any(p => 
                    p.Info.AssemblyPath.Equals(pluginFile, StringComparison.OrdinalIgnoreCase));
            }

            if (!alreadyLoaded)
            {
                await LoadPluginAsync(pluginFile);
            }
        }
    }

    private async Task ConfigurePluginAsync(LoadedPlugin loadedPlugin)
    {
        var context = new PluginContext(this);
        loadedPlugin.Plugin.Configure(context);
        
        // Process collected contributions
        // Menu contributions, panel contributions, etc. would be processed here
        // For now, just store them for later use
        loadedPlugin.MenuContributions = context.MenuContributions.ToList();
        loadedPlugin.PanelContributions = context.PanelContributions.ToList();

        await Task.CompletedTask;
    }

    /// <summary>
    /// Gets menu contributions from all enabled plugins.
    /// </summary>
    public IEnumerable<IMenuContribution> GetAllMenuContributions()
    {
        lock (_lock)
        {
            return _loadedPlugins
                .Where(p => p.Info.IsEnabled)
                .SelectMany(p => p.MenuContributions)
                .ToList();
        }
    }

    /// <summary>
    /// Gets panel contributions from all enabled plugins.
    /// </summary>
    public IEnumerable<IPanelContribution> GetAllPanelContributions()
    {
        lock (_lock)
        {
            return _loadedPlugins
                .Where(p => p.Info.IsEnabled)
                .SelectMany(p => p.PanelContributions)
                .ToList();
        }
    }

    private class LoadedPlugin
    {
        public required PluginInfo Info { get; init; }
        public required IPlugin Plugin { get; init; }
        public required PluginLoadContext LoadContext { get; init; }
        public required Assembly Assembly { get; init; }
        public List<IMenuContribution> MenuContributions { get; set; } = new();
        public List<IPanelContribution> PanelContributions { get; set; } = new();
    }
}

/// <summary>
/// Plugin context implementation for collecting contributions.
/// </summary>
internal class PluginContext : IPluginContext
{
    private readonly PluginManager _manager;
    private readonly List<IMenuContribution> _menuContributions = new();
    private readonly List<IPanelContribution> _panelContributions = new();
    private readonly List<IPluginSettingsContribution> _settingsContributions = new();
    private readonly List<Type> _handlerTypes = new();

    public PluginContext(PluginManager manager)
    {
        _manager = manager;
    }

    public IReadOnlyList<IMenuContribution> MenuContributions => _menuContributions;
    public IReadOnlyList<IPanelContribution> PanelContributions => _panelContributions;
    public IReadOnlyList<IPluginSettingsContribution> SettingsContributions => _settingsContributions;
    public IReadOnlyList<Type> HandlerTypes => _handlerTypes;

    public void AddMenuContribution(IMenuContribution contribution)
    {
        _menuContributions.Add(contribution);
    }

    public void AddPanelContribution(IPanelContribution contribution)
    {
        _panelContributions.Add(contribution);
    }

    public void AddSettingsContribution(IPluginSettingsContribution contribution)
    {
        _settingsContributions.Add(contribution);
    }

    public T? GetService<T>() where T : class
    {
        // For now, return null - in full implementation, would resolve from DI container
        return null;
    }

    public T GetRequiredService<T>() where T : class
    {
        return GetService<T>() ?? throw new InvalidOperationException($"Service {typeof(T).Name} not found");
    }

    public void RegisterHandler(Type handlerType)
    {
        _handlerTypes.Add(handlerType);
    }

    public void RegisterHandlers(IEnumerable<Type> handlerTypes)
    {
        _handlerTypes.AddRange(handlerTypes);
    }
}

