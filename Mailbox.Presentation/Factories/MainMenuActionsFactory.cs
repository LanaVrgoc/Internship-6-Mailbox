using Mailbox.Domain.Factories;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Auth;
using Mailbox.Presentation.Actions.Mails;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories;

public static class MainMenuActionsFactory
{
    public static IReadOnlyDictionary<string, IMenuAction> Create(AppServices services)
    {
        var isAdmin = services.Session.RequireUser().IsAdmin;

        return new MenuOptions()
            .AddOption("1", new MyMailsAction(services))
            .AddOption("2", new NewMailAction(services))
            .AddOption("0", new ExitAction(services, "Odjava"))
            .Build();
    }
}
