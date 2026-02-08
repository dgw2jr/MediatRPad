using System.Reflection;
using System.Runtime.Loader;

namespace MediatRPad.Avalonia.Plugins;

/// <summary>
/// Registry of assemblies shared between the host and plugins.
/// Plugins will use these assemblies from the host instead of loading their own copies.
/// </summary>
public class SharedAssemblyRegistry
{
    private readonly Dictionary<string, Assembly> _sharedAssemblies = new();
    private readonly HashSet<string> _sharedAssemblyPrefixes = new();

    public SharedAssemblyRegistry()
    {
        // Register assemblies that should be shared with plugins
        RegisterSharedAssemblyPrefixes();
        RegisterLoadedSharedAssemblies();
    }

    private void RegisterSharedAssemblyPrefixes()
    {
        // Core framework assemblies
        _sharedAssemblyPrefixes.Add("System");
        _sharedAssemblyPrefixes.Add("Microsoft");
        _sharedAssemblyPrefixes.Add("netstandard");
        
        // Avalonia assemblies
        _sharedAssemblyPrefixes.Add("Avalonia");
        
        // Dock assemblies
        _sharedAssemblyPrefixes.Add("Dock");
        
        // MediatR and related
        _sharedAssemblyPrefixes.Add("MediatR");
        
        // Autofac
        _sharedAssemblyPrefixes.Add("Autofac");
        
        // CommunityToolkit
        _sharedAssemblyPrefixes.Add("CommunityToolkit");
        
        // Our abstractions - plugins must use the host's version
        _sharedAssemblyPrefixes.Add("MediatRPad.Abstractions");
    }

    private void RegisterLoadedSharedAssemblies()
    {
        // Register all currently loaded assemblies that match our prefixes
        foreach (var assembly in AssemblyLoadContext.Default.Assemblies)
        {
            var name = assembly.GetName().Name;
            if (name != null && IsSharedAssemblyPrefix(name))
            {
                _sharedAssemblies[name] = assembly;
            }
        }
    }

    /// <summary>
    /// Tries to get a shared assembly by name.
    /// </summary>
    public bool TryGetSharedAssembly(AssemblyName assemblyName, out Assembly? assembly)
    {
        var name = assemblyName.Name;
        if (name == null)
        {
            assembly = null;
            return false;
        }

        // First check if we've already cached this assembly
        if (_sharedAssemblies.TryGetValue(name, out assembly))
        {
            return true;
        }

        // Check if this matches a shared prefix
        if (IsSharedAssemblyPrefix(name))
        {
            // Try to load from default context
            try
            {
                assembly = AssemblyLoadContext.Default.LoadFromAssemblyName(assemblyName);
                if (assembly != null)
                {
                    _sharedAssemblies[name] = assembly;
                    return true;
                }
            }
            catch
            {
                // Not available in default context
            }
        }

        assembly = null;
        return false;
    }

    /// <summary>
    /// Checks if an assembly name starts with a shared prefix.
    /// </summary>
    private bool IsSharedAssemblyPrefix(string assemblyName)
    {
        foreach (var prefix in _sharedAssemblyPrefixes)
        {
            if (assemblyName.Equals(prefix, StringComparison.OrdinalIgnoreCase) ||
                assemblyName.StartsWith(prefix + ".", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Adds an additional shared assembly prefix.
    /// </summary>
    public void AddSharedPrefix(string prefix)
    {
        _sharedAssemblyPrefixes.Add(prefix);
    }

    /// <summary>
    /// Gets the list of shared assembly prefixes.
    /// </summary>
    public IReadOnlyCollection<string> SharedPrefixes => _sharedAssemblyPrefixes;
}

