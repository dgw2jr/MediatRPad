namespace MediatRPad.Abstractions;

/// <summary>
/// Defines the available dock regions where panels can be placed.
/// </summary>
public enum DockRegion
{
    /// <summary>
    /// Left side panel area.
    /// </summary>
    Left,

    /// <summary>
    /// Right side panel area.
    /// </summary>
    Right,

    /// <summary>
    /// Bottom panel area.
    /// </summary>
    Bottom,

    /// <summary>
    /// Center document area (tabbed documents).
    /// </summary>
    Center,

    /// <summary>
    /// Floating window.
    /// </summary>
    Float
}

