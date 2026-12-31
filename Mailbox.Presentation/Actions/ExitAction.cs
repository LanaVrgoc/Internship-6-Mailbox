using Mailbox.Domain.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions;

public class ExitAction : IMenuAction
{
    private readonly AppServices? _services;

    public ExitAction(string description = "Exit")
    {
        Description = description;
        _services = null;
    }

    public ExitAction(AppServices services, string description = "Exit")
    {
        Description = description;
        _services = services;
    }

    public string Description { get; }

    public bool Execute()
    {
        _services?.Session.Logout();
        return true;
    }
}
