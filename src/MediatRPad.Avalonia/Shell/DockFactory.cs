using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Dock.Avalonia.Controls;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.Mvvm;
using Dock.Model.Mvvm.Controls;
using MediatRPad.Avalonia.Documents;
using MediatRPad.Avalonia.Panels;

namespace MediatRPad.Avalonia.Shell;

/// <summary>
/// Factory for creating the dock layout.
/// </summary>
public class DockFactory : Factory
{
    private IRootDock? _rootDock;
    private IDocumentDock? _documentDock;

    public IDocumentDock? DocumentDock => _documentDock;

    public override IRootDock CreateLayout()
    {
        // Create document editor
        var documentEditor = new DocumentEditorViewModel
        {
            Id = "DocumentEditor",
            Title = "Untitled"
        };

        // Create output panel
        var outputPanel = new OutputPanelViewModel
        {
            Id = "Output",
            Title = "Output"
        };

        // Create document dock (center area for document tabs)
        _documentDock = new DocumentDock
        {
            Id = "DocumentDock",
            Title = "Documents",
            Proportion = double.NaN,
            IsCollapsable = false,
            VisibleDockables = CreateList<IDockable>(documentEditor),
            ActiveDockable = documentEditor
        };

        // Create tool dock for bottom panels
        var bottomToolDock = new ToolDock
        {
            Id = "BottomToolDock",
            Title = "Tools",
            Proportion = 0.25,
            VisibleDockables = CreateList<IDockable>(outputPanel),
            ActiveDockable = outputPanel,
            Alignment = Alignment.Bottom
        };

        // Create proportional dock with document area and bottom panel
        var proportionalDock = new ProportionalDock
        {
            Id = "MainLayout",
            Orientation = Orientation.Vertical,
            Proportion = double.NaN,
            VisibleDockables = CreateList<IDockable>(
                _documentDock,
                new ProportionalDockSplitter(),
                bottomToolDock
            )
        };

        // Create root dock
        _rootDock = new RootDock
        {
            Id = "Root",
            Title = "Root",
            IsCollapsable = false,
            VisibleDockables = CreateList<IDockable>(proportionalDock),
            ActiveDockable = proportionalDock,
            DefaultDockable = proportionalDock
        };

        return _rootDock;
    }

    public override void InitLayout(IDockable layout)
    {
        ContextLocator = new Dictionary<string, Func<object?>>
        {
            ["DocumentEditor"] = () => layout,
            ["Output"] = () => layout
        };

        DockableLocator = new Dictionary<string, Func<IDockable?>>
        {
            ["Root"] = () => _rootDock,
            ["DocumentDock"] = () => _documentDock
        };

        HostWindowLocator = new Dictionary<string, Func<IHostWindow?>>
        {
            [nameof(IDockWindow)] = () => new HostWindow()
        };

        base.InitLayout(layout);
    }
}

