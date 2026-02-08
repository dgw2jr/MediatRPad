# MediatRPad Architecture Redesign Plan

> **Date**: February 7, 2026  
> **Target Framework**: .NET 10 with Avalonia UI  
> **Key Libraries**: [Dock](https://github.com/wieslawsoltes/Dock), MediatR, Autofac, ReactiveUI

## Overview

Introduce a fully isolated plugin system using `AssemblyLoadContext` with shared dependency resolution, dockable panel layout using the Dock library, persisted user layout, and a settings panel for plugin management.

---

## Current Architecture Analysis

### Strengths Already in Place
- MediatR decouples commands from UI (message handlers are discoverable)
- Attribute-based menu registration (`ToolBarButtonMetaData`) enables auto-discovery
- Autofac assembly scanning in `MediatRModule` finds handlers automatically
- `IMainFormComponent` marker interface for component registration

### Limitations
- Layout is hardcoded in `MainToolStripContainer` (top/content/bottom zones only)
- Menu structure requires core classes (`FileMenu`, `HelpMenu`) — not dynamically extensible
- Plugins would need to be compiled into the main assembly
- Notification handlers directly reference concrete UI controls (`FileContentsTextBox`, `BottomStatusStripLabel`)

---

## Architecture Decisions

| Decision | Choice | Rationale |
|----------|--------|-----------|
| Plugin Isolation | Full `AssemblyLoadContext` | Enables hot-reload/unloading of plugins |
| Layout Persistence | JSON file save | User preferences preserved across sessions |
| Docking Library | [Dock](https://github.com/wieslawsoltes/Dock) | MIT licensed, Avalonia-native, feature-rich |
| Dependency Resolution | Shared from host | Avoid duplicate assemblies, reduce memory |
| Plugin Management | Settings panel UI | User-friendly enable/disable with configuration |

---

## Implementation Steps

### Step 1: Create `MediatRPad.Abstractions` Shared Library

Define plugin contracts referenced by both core and plugins:

- `IPlugin` with `string Id`, `string Name`, `Version Version`, `void Configure(IPluginContext context)`
- `IPluginContext` exposing `IServiceCollection`, `IMenuBuilder`, `IDockLayoutBuilder`
- `IMenuContribution` with `string MenuName`, `string ItemText`, `int Order`, `ICommand Command`
- `IPanelContribution` with `string Id`, `string Title`, `DockRegion PreferredRegion`, `Func<Control> CreateView`
- `DockRegion` enum: `Left`, `Right`, `Bottom`, `Center`, `Float`
- UI abstractions: `IDocumentEditor`, `IStatusBar`, `IDialogService`
- `IPluginSettings` with `bool IsEnabled`, `Dictionary<string,object> Configuration`

### Step 2: Build Plugin Loader with `AssemblyLoadContext` and Shared Dependency Resolution

Create isolated yet efficient plugin loading:

- `PluginLoadContext : AssemblyLoadContext` with `isCollectible: true`
- Override `Load(AssemblyName)` to check host's shared assemblies first (`MediatRPad.Abstractions`, `MediatR`, `Avalonia.*`, `ReactiveUI`, `System.*`)
- Maintain `SharedAssemblyRegistry` listing assemblies/versions provided by host
- Plugin assemblies only load their unique dependencies into their own context
- `IPluginManager` with `LoadPlugin()`, `UnloadPlugin()`, `EnablePlugin()`, `DisablePlugin()`, `IReadOnlyList<PluginInfo> Plugins`

### Step 3: Integrate Dock Library for Layout

Add [Dock](https://github.com/wieslawsoltes/Dock) NuGet package:

- Create `ShellViewModel : RootDock` as the main layout container
- Define `ILayoutService` that builds docking structure from `IPanelContribution` instances
- Map `DockRegion` to Dock's `IToolDock` (side panels) and `IDocumentDock` (center tabs)
- Default layout: center=document editor, bottom=output/status panel

### Step 4: Persist Layout to User Settings

Implement layout save/restore:

- Serialize `IDock` state to JSON using Dock's `DockSerializer`
- Save to `%APPDATA%/MediatRPad/layout.json` (Windows) or `~/.config/MediatRPad/` (Linux/macOS)
- `ILayoutPersistence` with `SaveLayout()`, `LoadLayout()`, `ResetToDefault()`
- Auto-save on `ApplicationClosingNotification`; restore on startup

### Step 5: Refactor Notification Handlers to Use Abstractions

Update existing handlers to be UI-agnostic:

| Current Handler | Change |
|----------------|--------|
| `WriteFileContentsToTextBoxWhenOpenFileDialogResultSuccessfulNotificationHandler` | Inject `IDocumentEditor` instead of `FileContentsTextBox` |
| `SetStatusBarLabelTextWhenOpenFileDialogResultSuccessfulNotificationHandler` | Inject `IStatusBar` instead of `BottomStatusStripLabel` |
| `OpenFileMessageHandler` | Inject `IDialogService` instead of WinForms `OpenFileDialog` |
| `SaveFileMessageHandler` | Inject `IDialogService` instead of WinForms `SaveFileDialog` |

### Step 6: Make Menu System Fully Dynamic

Remove static `FileMenu`/`HelpMenu` classes:

- Core app registers menus via `IMenuContribution` same as plugins
- `IMenuService` aggregates contributions, builds `MenuViewModel` hierarchy
- Bind to Avalonia `Menu` via `ItemsSource`
- Plugins can extend existing menus or add new top-level menus

### Step 7: Add Plugin Lifecycle Notifications

MediatR notifications for extensibility:

- `ApplicationStartedNotification`, `ApplicationClosingNotification`
- `PluginLoadedNotification`, `PluginUnloadedNotification`, `PluginEnabledNotification`, `PluginDisabledNotification`
- `DocumentOpenedNotification`, `DocumentClosedNotification`, `DocumentSavedNotification`
- `LayoutChangedNotification`

### Step 8: Create Settings Panel with Plugin Management UI

Add a settings/preferences panel:

- Contribute as `IPanelContribution` or open as modal dialog via `IDialogService`
- `SettingsViewModel` with sections: General, Appearance, Plugins, Layout
- **Plugins section**: List installed plugins with toggle switches (enable/disable), version info, description
- **Per-plugin settings**: Plugins can contribute `IPluginSettingsView` for custom configuration UI
- Persist to `%APPDATA%/MediatRPad/settings.json`; `ISettingsService` with `Load()`, `Save()`, `Get<T>(key)`, `Set<T>(key, value)`

---

## Project Structure

```
MediatRPad/
├── MediatRPad.sln
├── src/
│   ├── MediatRPad.Abstractions/        # Contracts (plugins reference only this)
│   │   ├── IPlugin.cs
│   │   ├── IPluginContext.cs
│   │   ├── Contributions/
│   │   │   ├── IMenuContribution.cs
│   │   │   ├── IPanelContribution.cs
│   │   │   └── IPluginSettingsView.cs
│   │   ├── Services/
│   │   │   ├── IDocumentEditor.cs
│   │   │   ├── IStatusBar.cs
│   │   │   ├── IDialogService.cs
│   │   │   ├── ILayoutService.cs
│   │   │   └── ISettingsService.cs
│   │   └── Notifications/
│   │       ├── ApplicationLifecycleNotifications.cs
│   │       ├── PluginLifecycleNotifications.cs
│   │       └── DocumentNotifications.cs
│   │
│   ├── MediatRPad.Core/                # Business logic, handlers (no UI)
│   │   ├── MessageHandlers/
│   │   ├── NotificationHandlers/
│   │   ├── Services/
│   │   │   └── SettingsService.cs
│   │   └── Modules/
│   │       └── CoreModule.cs           # Autofac registrations
│   │
│   └── MediatRPad.Avalonia/            # Avalonia UI implementation
│       ├── App.axaml
│       ├── Program.cs
│       ├── Shell/
│       │   ├── ShellView.axaml         # Main window with Dock
│       │   └── ShellViewModel.cs       # RootDock implementation
│       ├── Documents/
│       │   ├── DocumentEditorView.axaml
│       │   └── DocumentEditorViewModel.cs
│       ├── Panels/
│       │   ├── StatusBarView.axaml
│       │   └── OutputPanelView.axaml
│       ├── Settings/
│       │   ├── SettingsView.axaml
│       │   ├── SettingsViewModel.cs
│       │   ├── PluginSettingsView.axaml
│       │   └── PluginSettingsViewModel.cs
│       ├── Services/
│       │   ├── AvaloniaDialogService.cs
│       │   ├── LayoutPersistenceService.cs
│       │   └── SharedAssemblyRegistry.cs
│       ├── Plugins/
│       │   ├── PluginLoadContext.cs
│       │   ├── PluginManager.cs
│       │   └── PluginInfo.cs
│       └── Modules/
│           └── AvaloniaModule.cs
│
├── plugins/                            # External plugins (loaded at runtime)
│   └── (empty, plugins added here)
│
└── examples/
    └── MediatRPad.Plugin.Example/      # Sample plugin project
        ├── MediatRPad.Plugin.Example.csproj
        ├── ExamplePlugin.cs
        └── ExamplePanelView.axaml
```

---

## Shared Dependency Resolution

```
┌─────────────────────────────────────────────────────────────┐
│  Host Application (MediatRPad.Avalonia)                     │
│  ┌────────────────────────────────────────────────────────┐ │
│  │ Default AssemblyLoadContext                            │ │
│  │  • MediatRPad.Abstractions.dll                         │ │
│  │  • MediatR.dll                                         │ │
│  │  • Avalonia.*.dll                                      │ │
│  │  • Autofac.dll                                         │ │
│  │  • ReactiveUI.dll                                      │ │
│  └────────────────────────────────────────────────────────┘ │
│                          ▲                                  │
│         ┌────────────────┴────────────────┐                 │
│         │ SharedAssemblyRegistry          │                 │
│         │ (resolves shared deps from host)│                 │
│         └────────────────┬────────────────┘                 │
│                          │                                  │
│  ┌───────────────────────┼───────────────────────┐          │
│  │                       │                       │          │
│  ▼                       ▼                       ▼          │
│ ┌──────────────┐  ┌──────────────┐  ┌──────────────┐        │
│ │PluginContext │  │PluginContext │  │PluginContext │        │
│ │   (Plugin A) │  │   (Plugin B) │  │   (Plugin C) │        │
│ │              │  │              │  │              │        │
│ │ PluginA.dll  │  │ PluginB.dll  │  │ PluginC.dll  │        │
│ │ UniqueLib.dll│  │ OtherLib.dll │  │ (no unique)  │        │
│ └──────────────┘  └──────────────┘  └──────────────┘        │
│   collectible       collectible       collectible           │
└─────────────────────────────────────────────────────────────┘
```

---

## Settings Panel Wireframe

```
┌─────────────────────────────────────────────────────────┐
│ Settings                                           [X]  │
├─────────────┬───────────────────────────────────────────┤
│             │                                           │
│ ▸ General   │  Plugins                                  │
│ ▸ Appearance│  ─────────────────────────────────────    │
│ ▶ Plugins   │                                           │
│ ▸ Layout    │  ┌─────────────────────────────────────┐  │
│             │  │ [✓] Example Plugin         v1.0.0   │  │
│             │  │     Adds example panel              │  │
│             │  │                        [Settings]   │  │
│             │  ├─────────────────────────────────────┤  │
│             │  │ [✓] Markdown Preview       v2.1.0   │  │
│             │  │     Live markdown preview panel     │  │
│             │  │                        [Settings]   │  │
│             │  ├─────────────────────────────────────┤  │
│             │  │ [ ] Syntax Highlighter     v1.5.2   │  │
│             │  │     Code syntax highlighting        │  │
│             │  │                        [Settings]   │  │
│             │  └─────────────────────────────────────┘  │
│             │                                           │
│             │  [Open Plugins Folder]  [Refresh]         │
│             │                                           │
├─────────────┴───────────────────────────────────────────┤
│                              [Reset Defaults]   [Close] │
└─────────────────────────────────────────────────────────┘
```

---

## Implementation Phases

| Phase | Focus | Key Deliverables | Status |
|-------|-------|------------------|--------|
| 1 | Foundation | `MediatRPad.Abstractions`, `MediatRPad.Core` with refactored handlers using interfaces | ✅ Complete |
| 2 | Avalonia Shell | Basic `MediatRPad.Avalonia` with Dock integration, document editor, status bar | ✅ Complete |
| 3 | Layout Persistence | `ILayoutService`, `ILayoutPersistence`, JSON save/restore | ⏳ Pending |
| 4 | Plugin System | `PluginLoadContext`, `PluginManager`, `SharedAssemblyRegistry`, example plugin | ⏳ Pending |
| 5 | Settings UI | Settings panel with plugin management, per-plugin configuration | ⏳ Pending |
| 6 | Polish | Dynamic menus, lifecycle notifications, hot-reload testing | ⏳ Pending |

---

## ReactiveUI Integration Notes

The current Windows Forms code uses `EventHandler` for menu clicks:

```csharp
// Current approach (Windows Forms)
public class ButtonConfiguration
{
    public string Text { get; set; }
    public EventHandler Click { get; set; }  // WinForms style
    public int Order { get; set; }
    public string ParentMenuName { get; set; }
}
```

In Avalonia with ReactiveUI, this becomes:

```csharp
// New approach (Avalonia + ReactiveUI)
public class MenuItemViewModel
{
    public string Text { get; set; }
    public ICommand Command { get; set; }  // MVVM style
    public int Order { get; set; }
    public string ParentMenuName { get; set; }
}

// DI registration creates ReactiveCommands that invoke MediatR
builder.RegisterAdapter<Meta<IRequest>, MenuItemViewModel>((ctx, m) =>
{
    var mediator = ctx.Resolve<IMediator>();
    return new MenuItemViewModel
    {
        Text = localizer.Localize((string)m.Metadata["Text"]),
        Order = (int)m.Metadata["Order"],
        ParentMenuName = (string)m.Metadata["ParentMenuName"],
        Command = ReactiveCommand.CreateFromTask(() => mediator.Send(m.Value))
    };
});
```

---

## Key Dependencies

| Package | Purpose |
|---------|---------|
| `Avalonia` | Cross-platform UI framework |
| `Avalonia.Desktop` | Desktop platform support |
| `Dock.Avalonia` | Dockable panel layout |
| `Dock.Model.ReactiveUI` | Dock integration with ReactiveUI |
| `ReactiveUI` | MVVM framework with reactive extensions |
| `MediatR` | Mediator pattern for decoupled messaging |
| `Autofac` | Dependency injection container |
| `System.Text.Json` | Settings/layout serialization |

---

## References

- [Dock Library](https://github.com/wieslawsoltes/Dock)
- [Avalonia UI](https://avaloniaui.net/)
- [ReactiveUI](https://www.reactiveui.net/)
- [AssemblyLoadContext Documentation](https://docs.microsoft.com/en-us/dotnet/core/dependency-loading/understanding-assemblyloadcontext)
- [MediatR](https://github.com/jbogard/MediatR)

