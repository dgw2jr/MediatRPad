namespace MediatRPad.Core;

/// <summary>
/// Constants for standard menu names.
/// </summary>
public static class MenuNames
{
    public const string File = "File";
    public const string Edit = "Edit";
    public const string View = "View";
    public const string Help = "Help";
}

/// <summary>
/// Constants for standard menu orders.
/// </summary>
public static class MenuOrder
{
    public const int File = 0;
    public const int Edit = 100;
    public const int View = 200;
    public const int Help = 900;
}

/// <summary>
/// Constants for standard menu item orders within the File menu.
/// </summary>
public static class FileMenuItemOrder
{
    public const int New = 0;
    public const int Open = 10;
    public const int Save = 20;
    public const int SaveAs = 30;
    public const int Print = 100;
    public const int Exit = 1000;
}

/// <summary>
/// Constants for standard menu item orders within the Help menu.
/// </summary>
public static class HelpMenuItemOrder
{
    public const int About = 1000;
}

