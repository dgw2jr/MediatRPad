using System.Text.Json;
using MediatRPad.Abstractions.Services;

namespace MediatRPad.Core.Services;

/// <summary>
/// JSON-based settings service that persists settings to a file.
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly string _settingsFilePath;
    private Dictionary<string, JsonElement> _settings = new();
    private readonly JsonSerializerOptions _jsonOptions;

    public SettingsService(string? settingsDirectory = null)
    {
        var directory = settingsDirectory ?? GetDefaultSettingsDirectory();
        Directory.CreateDirectory(directory);
        _settingsFilePath = Path.Combine(directory, "settings.json");
        
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };
    }

    private static string GetDefaultSettingsDirectory()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appData, "MediatRPad");
    }

    public T? Get<T>(string key)
    {
        if (_settings.TryGetValue(key, out var element))
        {
            return element.Deserialize<T>(_jsonOptions);
        }
        return default;
    }

    public T Get<T>(string key, T defaultValue)
    {
        if (_settings.TryGetValue(key, out var element))
        {
            var result = element.Deserialize<T>(_jsonOptions);
            return result ?? defaultValue;
        }
        return defaultValue;
    }

    public void Set<T>(string key, T value)
    {
        var json = JsonSerializer.SerializeToElement(value, _jsonOptions);
        _settings[key] = json;
    }

    public void Remove(string key)
    {
        _settings.Remove(key);
    }

    public bool Contains(string key)
    {
        return _settings.ContainsKey(key);
    }

    public async Task SaveAsync()
    {
        var json = JsonSerializer.Serialize(_settings, _jsonOptions);
        await File.WriteAllTextAsync(_settingsFilePath, json);
    }

    public async Task LoadAsync()
    {
        if (!File.Exists(_settingsFilePath))
        {
            _settings = new Dictionary<string, JsonElement>();
            return;
        }

        var json = await File.ReadAllTextAsync(_settingsFilePath);
        _settings = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, _jsonOptions) 
                    ?? new Dictionary<string, JsonElement>();
    }

    public void ResetToDefaults()
    {
        _settings.Clear();
    }
}

