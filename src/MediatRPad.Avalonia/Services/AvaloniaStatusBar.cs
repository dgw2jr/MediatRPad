using MediatRPad.Abstractions.Services;
using MediatRPad.Avalonia.Shell;

namespace MediatRPad.Avalonia.Services;

/// <summary>
/// Avalonia implementation of IStatusBar.
/// </summary>
public class AvaloniaStatusBar : IStatusBar
{
    private readonly Func<ShellViewModel?> _getShellViewModel;
    private readonly Dictionary<string, string> _statusSections = new();
    private System.Threading.Timer? _clearTimer;

    public AvaloniaStatusBar(Func<ShellViewModel?> getShellViewModel)
    {
        _getShellViewModel = getShellViewModel;
    }

    public void SetStatus(string message)
    {
        var shell = _getShellViewModel();
        if (shell != null)
        {
            shell.StatusText = message;
        }
    }

    public void SetStatus(string key, string message)
    {
        _statusSections[key] = message;
        UpdateCombinedStatus();
    }

    public void Clear()
    {
        _statusSections.Clear();
        SetStatus("Ready");
    }

    public void ShowTemporaryMessage(string message, TimeSpan duration)
    {
        SetStatus(message);
        
        _clearTimer?.Dispose();
        _clearTimer = new System.Threading.Timer(_ =>
        {
            SetStatus("Ready");
        }, null, duration, Timeout.InfiniteTimeSpan);
    }

    private void UpdateCombinedStatus()
    {
        var combined = string.Join(" | ", _statusSections.Values.Where(v => !string.IsNullOrEmpty(v)));
        SetStatus(string.IsNullOrEmpty(combined) ? "Ready" : combined);
    }
}

