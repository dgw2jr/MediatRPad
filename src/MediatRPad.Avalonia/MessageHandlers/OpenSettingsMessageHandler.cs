using Autofac;
using Avalonia.Controls;
using MediatR;
using MediatRPad.Abstractions.Services;
using MediatRPad.Avalonia.Settings;
using MediatRPad.Avalonia.Shell;
using MediatRPad.Core.Messages;

namespace MediatRPad.Avalonia.MessageHandlers;

/// <summary>
/// Handles opening the settings dialog.
/// </summary>
public class OpenSettingsMessageHandler : IRequestHandler<OpenSettingsMessage>
{
    private readonly ISettingsService _settingsService;
    private readonly IPluginManager _pluginManager;
    private readonly ShellView _shellView;

    public OpenSettingsMessageHandler(
        ISettingsService settingsService,
        IPluginManager pluginManager,
        ShellView shellView)
    {
        _settingsService = settingsService;
        _pluginManager = pluginManager;
        _shellView = shellView;
    }

    public async Task Handle(OpenSettingsMessage request, CancellationToken cancellationToken)
    {
        var viewModel = new SettingsViewModel(_settingsService, _pluginManager);
        var view = new SettingsView
        {
            DataContext = viewModel
        };

        await view.ShowDialog(_shellView);
    }
}

