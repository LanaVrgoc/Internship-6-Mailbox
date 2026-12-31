using Mailbox.Domain.Models;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails;

public class MoveMailAction : IMenuAction
{
    private readonly MailDetails _mail;

    public MoveMailAction(MailDetails mail)
    {
        _mail = mail;
    }

    public string Description => "Premjesti u mapu";

    public bool Execute()
    {
        var menu = MenuFactory.CreateMoveMailMenu(_mail);
        menu.Run();

        return menu.MailLeftFolder;
    }
}
