using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Items;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories;

public static class MailboxListItemActionsFactory
{
    public static Dictionary<string, IMenuAction> Create(IMailboxListService mailboxListService, int listId)
    {
        return new MenuOptions()
            .AddOption("1", new AddItemAction(mailboxListService, listId))
            .AddOption("2", new CompleteItemAction(mailboxListService, listId))
            .AddOption("0", new ExitAction("Back"))
            .Build();
    }
}
