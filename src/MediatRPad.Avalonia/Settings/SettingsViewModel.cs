using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatRPad.Abstractions.Services;

namespace MediatRPad.Avalonia.Settings;

/// <summary>
/// View model for the settings dialog.
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    private readonly IPluginManager _pluginManager;

    [ObservableProperty]
    private string _selectedSection = "General";

    [ObservableProperty]
    private ObservableCollection<PluginItemViewModel> _plugins = new();

    [ObservableProperty]
    private bool _isDirty;

    public SettingsViewModel(ISettingsService settingsService, IPluginManager pluginManager)
    {
        _settingsService = settingsService;
        _pluginManager = pluginManager;

        LoadPlugins();
    }

    public string[] Sections => ["General", "Appearance", "Plugins", "Layout"];

    private void LoadPlugins()
    {
        Plugins.Clear();
        foreach (var plugin in _pluginManager.Plugins)
        {
            var vm = new PluginItemViewModel(plugin, _pluginManager);
            Plugins.Add(vm);
        }
    }

    [RelayCommand]
    private async Task RefreshPlugins()
    {
        await _pluginManager.RefreshPluginsAsync();
        LoadPlugins();
    }

    [RelayCommand]
    private void OpenPluginsFolder()
    {
        var path = _pluginManager.PluginsDirectory;
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
        }
        catch
        {
            // Ignore errors opening folder
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        await _settingsService.SaveAsync();
        IsDirty = false;
    }

    [RelayCommand]
    private void ResetToDefaults()
    {
        _settingsService.ResetToDefaults();
        IsDirty = true;
    }
}

/// <summary>
/// View model for a single plugin in the settings list.
/// </summary>
public partial class PluginItemViewModel : ObservableObject
{
    private readonly PluginInfo _pluginInfo;
    private readonly IPluginManager _pluginManager;

    public PluginItemViewModel(PluginInfo pluginInfo, IPluginManager pluginManager)
    {
        _pluginInfo = pluginInfo;
        _pluginManager = pluginManager;
    }

    public string Id => _pluginInfo.Id;
    public string Name => _pluginInfo.Name;
    public string Description => _pluginInfo.Description;
    public string Version => _pluginInfo.Version.ToString();
    public bool IsLoaded => _pluginInfo.IsLoaded;
    public string? ErrorMessage => _pluginInfo.ErrorMessage;
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool IsEnabled
    {
        get => _pluginInfo.IsEnabled;
        set
        {
            if (_pluginInfo.IsEnabled != value)
            {
                _ = SetEnabledAsync(value);
            }
        }
    }

    private async Task SetEnabledAsync(bool enabled)
    {
        if (enabled)
        {
            await _pluginManager.EnablePluginAsync(Id);
        }
        else
        {
            await _pluginManager.DisablePluginAsync(Id);
        }
        OnPropertyChanged(nameof(IsEnabled));
    }

    [RelayCommand]
    private void OpenSettings()
    {
        // TODO: Open plugin-specific settings if available
    }
}

