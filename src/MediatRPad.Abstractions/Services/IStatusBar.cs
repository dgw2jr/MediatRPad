namespace MediatRPad.Abstractions.Services;

/// <summary>
/// Provides status bar functionality.
/// </summary>
public interface IStatusBar
{
    /// <summary>
    /// Sets the main status text.
    /// </summary>
    void SetStatus(string message);

    /// <summary>
    /// Sets the status text with a specific key (for multiple status sections).
    /// </summary>
    void SetStatus(string key, string message);

    /// <summary>
    /// Clears the status bar.
    /// </summary>
    void Clear();

    /// <summary>
    /// Shows a temporary status message that auto-clears after a delay.
    /// </summary>
    void ShowTemporaryMessage(string message, TimeSpan duration);
}

