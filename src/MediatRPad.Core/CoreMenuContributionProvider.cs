using System.Windows.Input;
using MediatR;
using MediatRPad.Abstractions.Contributions;
using MediatRPad.Abstractions.Services;
using MediatRPad.Core.Messages;

namespace MediatRPad.Core;

/// <summary>
/// Provides the default menu contributions for the core application.
/// </summary>
public class CoreMenuContributionProvider
{
    private readonly IMediator _mediator;
    private readonly ILocalizer _localizer;

    public CoreMenuContributionProvider(IMediator mediator, ILocalizer localizer)
    {
        _mediator = mediator;
        _localizer = localizer;
    }

    /// <summary>
    /// Gets all core menu contributions.
    /// </summary>
    public IEnumerable<IMenuContribution> GetContributions()
    {
        yield return CreateMenuContribution(
            MenuNames.File,
            "New",
            FileMenuItemOrder.New,
            new NewFileMessage(),
            "Ctrl+N");

        yield return CreateMenuContribution(
            MenuNames.File,
            "Open",
            FileMenuItemOrder.Open,
            new OpenFileMessage(),
            "Ctrl+O");

        yield return CreateMenuContribution(
            MenuNames.File,
            "Save",
            FileMenuItemOrder.Save,
            new SaveFileMessage(),
            "Ctrl+S");

        yield return CreateMenuContribution(
            MenuNames.File,
            "SaveAs",
            FileMenuItemOrder.SaveAs,
            new SaveFileAsMessage(),
            "Ctrl+Shift+S");

        yield return CreateMenuContribution(
            MenuNames.File,
            "Print",
            FileMenuItemOrder.Print,
            new PrintFileMessage(),
            "Ctrl+P");

        yield return CreateMenuContribution(
            MenuNames.File,
            "Exit",
            FileMenuItemOrder.Exit,
            new ExitMessage(),
            "Alt+F4");

        yield return CreateMenuContribution(
            MenuNames.Edit,
            "Settings",
            EditMenuItemOrder.Settings,
            new OpenSettingsMessage(),
            "Ctrl+,");

        yield return CreateMenuContribution(
            MenuNames.View,
            "Output",
            ViewMenuItemOrder.Output,
            new TogglePanelMessage { PanelId = "Output" });

        yield return CreateMenuContribution(
            MenuNames.View,
            "Reset Layout",
            ViewMenuItemOrder.ResetLayout,
            new ResetLayoutMessage());

        yield return CreateMenuContribution(
            MenuNames.Help,
            "About",
            HelpMenuItemOrder.About,
            new AboutMessage());
    }

    private MenuContribution CreateMenuContribution<TRequest>(
        string menuName,
        string itemKey,
        int order,
        TRequest request,
        string? keyboardShortcut = null) where TRequest : IRequest
    {
        return new MenuContribution
        {
            MenuName = menuName,
            ItemText = _localizer.Localize(itemKey),
            Order = order,
            Command = new MediatRCommand<TRequest>(_mediator, request),
            KeyboardShortcut = keyboardShortcut
        };
    }
}

/// <summary>
/// ICommand implementation that sends a MediatR request.
/// </summary>
public class MediatRCommand<TRequest> : ICommand where TRequest : IRequest
{
    private readonly IMediator _mediator;
    private readonly TRequest _request;
    private bool _isExecuting;

    public MediatRCommand(IMediator mediator, TRequest request)
    {
        _mediator = mediator;
        _request = request;
    }

    public bool CanExecute(object? parameter) => !_isExecuting;

    public async void Execute(object? parameter)
    {
        if (_isExecuting) return;

        try
        {
            _isExecuting = true;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            await _mediator.Send(_request);
        }
        finally
        {
            _isExecuting = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? CanExecuteChanged;
}

