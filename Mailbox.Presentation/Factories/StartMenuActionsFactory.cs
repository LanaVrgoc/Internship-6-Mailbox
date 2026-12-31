using Mailbox.Domain.Factories;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Auth;
using Mailbox.Presentation.Actions.Items;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories;

public static class StartMenuActionsFactory
{
    public static IReadOnlyDictionary<string, IMenuAction> Create(AppServices services)
    {
        return new MenuOptions()
            .AddOption("1", new LoginAction(services))
            .AddOption("2", new RegisterAction(services))
            .AddOption("0", new ExitAction(services, "Izlaz iz aplikacije"))
            .Build();
    }
}
