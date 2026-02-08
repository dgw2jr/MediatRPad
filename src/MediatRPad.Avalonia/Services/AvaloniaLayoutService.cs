using MediatRPad.Abstractions;
using MediatRPad.Abstractions.Services;
namespace MediatRPad.Avalonia.Services;
/// <summary>
/// Simplified layout service without dock framework.
/// </summary>
public class AvaloniaLayoutService : ILayoutService
{
    public void AddPanel(string id, string title, object content, DockRegion region = DockRegion.Bottom)
    {
        // Not implemented in simplified layout
    }
    public void RemovePanel(string id)
    {
        // Not implemented in simplified layout
    }
    public void ShowPanel(string id)
    {
        // Not implemented in simplified layout
    }
    public void HidePanel(string id)
    {
        // Not implemented in simplified layout
    }
    public void TogglePanel(string id)
    {
        // Not implemented in simplified layout
    }
    public bool IsPanelVisible(string id)
    {
        return false;
    }
    public IEnumerable<string> GetPanelIds()
    {
        return [];
    }
    public void ResetToDefault()
    {
        // Not implemented in simplified layout
    }
}
