using MediatR;

namespace MediatRPad.Core.Messages;

/// <summary>
/// Message to open a file.
/// </summary>
public class OpenFileMessage : IRequest
{
}

/// <summary>
/// Message to save the current file.
/// </summary>
public class SaveFileMessage : IRequest
{
}

/// <summary>
/// Message to save the current file with a new name.
/// </summary>
public class SaveFileAsMessage : IRequest
{
}

/// <summary>
/// Message to create a new file.
/// </summary>
public class NewFileMessage : IRequest
{
}

/// <summary>
/// Message to print the current document.
/// </summary>
public class PrintFileMessage : IRequest
{
}

/// <summary>
/// Message to exit the application.
/// </summary>
public class ExitMessage : IRequest
{
}

/// <summary>
/// Message to show the about dialog.
/// </summary>
public class AboutMessage : IRequest
{
}

