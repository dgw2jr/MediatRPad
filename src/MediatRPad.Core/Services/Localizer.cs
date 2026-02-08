using System.Globalization;
using System.Resources;
using MediatRPad.Abstractions.Services;

namespace MediatRPad.Core.Services;

/// <summary>
/// Resource-based localizer implementation.
/// </summary>
public class ResourceLocalizer : ILocalizer
{
    private readonly ResourceManager? _resourceManager;
    private CultureInfo _currentCulture;

    public ResourceLocalizer(ResourceManager? resourceManager = null)
    {
        _resourceManager = resourceManager;
        _currentCulture = CultureInfo.CurrentCulture;
    }

    public string CurrentCulture => _currentCulture.Name;

    public string Localize(string key)
    {
        if (_resourceManager == null)
        {
            return key;
        }

        try
        {
            var value = _resourceManager.GetString(key, _currentCulture);
            return value ?? key;
        }
        catch
        {
            return key;
        }
    }

    public string Localize(string key, params object[] args)
    {
        var format = Localize(key);
        try
        {
            return string.Format(_currentCulture, format, args);
        }
        catch
        {
            return format;
        }
    }

    public void SetCulture(string cultureCode)
    {
        _currentCulture = new CultureInfo(cultureCode);
        CultureInfo.CurrentCulture = _currentCulture;
        CultureInfo.CurrentUICulture = _currentCulture;
    }
}

/// <summary>
/// Simple dictionary-based localizer for testing or simple use cases.
/// </summary>
public class DictionaryLocalizer : ILocalizer
{
    private readonly Dictionary<string, Dictionary<string, string>> _translations = new();
    private string _currentCulture = "en-US";

    public string CurrentCulture => _currentCulture;

    public void AddTranslation(string culture, string key, string value)
    {
        if (!_translations.ContainsKey(culture))
        {
            _translations[culture] = new Dictionary<string, string>();
        }
        _translations[culture][key] = value;
    }

    public string Localize(string key)
    {
        if (_translations.TryGetValue(_currentCulture, out var cultureDict) &&
            cultureDict.TryGetValue(key, out var value))
        {
            return value;
        }

        // Fallback to English
        if (_currentCulture != "en-US" &&
            _translations.TryGetValue("en-US", out var englishDict) &&
            englishDict.TryGetValue(key, out var englishValue))
        {
            return englishValue;
        }

        return key;
    }

    public string Localize(string key, params object[] args)
    {
        var format = Localize(key);
        try
        {
            return string.Format(format, args);
        }
        catch
        {
            return format;
        }
    }

    public void SetCulture(string cultureCode)
    {
        _currentCulture = cultureCode;
    }
}

