using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Lists;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories;

public static class MailboxListActionsFactory
{
    public static Dictionary<string, IMenuAction> Create(IMailboxListService mailboxListService)
    {
        return new MenuOptions()
            .AddOption("1", new CreateListAction(mailboxListService))
            .AddOption("2", new ShowListsAction(mailboxListService))
            .AddOption("3", new ArchiveListAction(mailboxListService))
            .AddOption("4", new DeleteListAction(mailboxListService))
            .AddOption("5", new OpenListAction(mailboxListService))
            .AddOption("0", new ExitAction())
            .Build();
    }
}
