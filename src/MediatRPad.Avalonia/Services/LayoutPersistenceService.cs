using MediatRPad.Abstractions.Services;
namespace MediatRPad.Avalonia.Services;
/// <summary>
/// Simplified layout persistence service.
/// </summary>
public class LayoutPersistenceService : ILayoutPersistence
{
    public bool HasSavedLayout => false;
    public Task SaveLayoutAsync()
    {
        return Task.CompletedTask;
    }
    public Task<bool> LoadLayoutAsync()
    {
        return Task.FromResult(false);
    }
    public Task ResetToDefaultAsync()
    {
        return Task.CompletedTask;
    }
}
