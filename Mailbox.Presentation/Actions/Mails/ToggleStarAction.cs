using Mailbox.Domain.Factories;
using Mailbox.Domain.Models;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails;

public class ToggleStarAction : IMenuAction
{
    private readonly AppServices _services;
    private readonly MailDetails _mail;

    public ToggleStarAction(AppServices services, MailDetails mail)
    {
        _services = services;
        _mail = mail;
    }

    public string Description => _mail.IsStarred ? "Ukloni oznaku" : "Označi";

    public bool Execute()
    {
        var result = _services.Mail.ToggleStar(_services.Session.RequireUser().Id, _mail.Id);

        if (!result.IsSuccess)
        {
            Writer.Result(result);
            Reader.PressAnyKey();
        }

        return false;
    }
}
