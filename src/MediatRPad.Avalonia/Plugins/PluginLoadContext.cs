using System.Reflection;
using System.Runtime.Loader;

namespace MediatRPad.Avalonia.Plugins;

/// <summary>
/// Custom AssemblyLoadContext for loading plugins with isolation.
/// Collectible to support hot-reload/unloading.
/// </summary>
public class PluginLoadContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver _resolver;
    private readonly SharedAssemblyRegistry _sharedRegistry;

    public PluginLoadContext(string pluginPath, SharedAssemblyRegistry sharedRegistry) 
        : base(isCollectible: true)
    {
        _resolver = new AssemblyDependencyResolver(pluginPath);
        _sharedRegistry = sharedRegistry;
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        // First, check if this is a shared assembly that should come from the host
        if (_sharedRegistry.TryGetSharedAssembly(assemblyName, out var sharedAssembly))
        {
            return sharedAssembly;
        }

        // Otherwise, try to load from the plugin's directory
        var assemblyPath = _resolver.ResolveAssemblyToPath(assemblyName);
        if (assemblyPath != null)
        {
            return LoadFromAssemblyPath(assemblyPath);
        }

        // Fall back to default context
        return null;
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        var libraryPath = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
        if (libraryPath != null)
        {
            return LoadUnmanagedDllFromPath(libraryPath);
        }

        return IntPtr.Zero;
    }
}

