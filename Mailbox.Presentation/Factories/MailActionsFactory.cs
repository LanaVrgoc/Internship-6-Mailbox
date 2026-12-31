using Mailbox.Domain.Factories;
using Mailbox.Domain.Models;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Mails;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories;

public static class MailActionsFactory
{
    public static IReadOnlyDictionary<string, IMenuAction> Create(AppServices services, MailDetails mail)
    {
        return new MenuOptions()
            .AddOptionIf("1", mail.CanReply, new ReplyMailAction(services, mail))
            .AddOption("2", new ToggleStarAction(services, mail))
            .AddOption("3", new MoveMailAction(mail)) //dodaj
            .AddOption("4", new DeleteMailAction(services, mail))
            .AddOption("0", new ExitAction(services, "Povratak"))
            .Build();
    }
}
