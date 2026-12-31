using Mailbox.Data.Entities;
using Mailbox.Data.Enums;
using Mailbox.Domain.Factories;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails;
public class ShowFolderAction : IMenuAction
{
    private readonly AppServices _services;
    private readonly Folder _folder;

    public ShowFolderAction(AppServices services, Folder folder)
    {
        _services = services;
        _folder = folder;
    }

    public string Description => _folder.Name;

    public bool Execute()
    {
        var user = _services.Session.RequireUser();
        string? notice = null;

        while (true)
        {
            var mails = _services.Mail.GetFolderMails(user.Id, _folder);

            Console.Clear();
            Writer.Title(_folder.Name);
            Writer.Hint("Format: id - pošiljatelj - naslov - datum" +
                        (_folder.Type == FolderType.Sent ? " (u mapi Poslano prikazani su primatelji)" : "") +
                        ". Nepročitani mailovi označeni su sa *.");
            Console.WriteLine();

            if (mails.Count == 0)
                Writer.Hint("Mapa je prazna.");

            foreach (var mail in mails)
            {
                var marker = mail.IsRead ? " " : "*";
                var line = $"{marker} {mail.Id} - {mail.Participants} - {mail.Subject} - {DateHelper.Format(mail.SentAt)}";

                Writer.Line(line, mail.IsRead ? ConsoleColor.Gray : ConsoleColor.Yellow);
            }

            if (notice is not null)
            {
                Console.WriteLine();
                Writer.Error(notice);
                notice = null;
            }

            Console.WriteLine();
            var input = Reader.ReadInput(mails.Count > 0
                ? "Upiši id maila za otvaranje (0 = povratak) > "
                : "Upiši 0 za povratak > ");

            if (input == "0")
                return false;

            notice = $"Neispravan unos '{input}'. Upiši id maila s popisa ili 0 za povratak.";
        }
    }
}
