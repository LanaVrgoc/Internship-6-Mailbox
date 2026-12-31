using Mailbox.Data.Enums;
using Mailbox.Domain.Factories;
using Mailbox.Domain.Models;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails;

public class DeleteMailAction : IMenuAction
{
    private readonly AppServices _services;
    private readonly MailDetails _mail;

    public DeleteMailAction(AppServices services, MailDetails mail)
    {
        _services = services;
        _mail = mail;
    }

    public string Description => "Izbriši";

    public bool Execute()
    {
        if (_mail.FolderType == FolderType.Trash)
        {
            Writer.Warning("Mail se nalazi u Smeću. Brisanjem će biti TRAJNO obrisan i to se ne može poništiti.");

            if (!Reader.Confirm("Trajno izbrisati mail?"))
            {
                Writer.Warning("Brisanje je otkazano.");
                Reader.PressAnyKey();
                return false;
            }
        }

        var result = _services.Mail.DeleteMail(_services.Session.RequireUser().Id, _mail.Id);

        Writer.Result(result);
        Reader.PressAnyKey();

        return result.IsSuccess;
    }
}
