using Mailbox.Domain.Factories;
using Mailbox.Domain.Models;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus;
public class MailMenu : BaseMenu
{
    private readonly AppServices _services;
    private readonly int _messageId;
    private MailDetails? _mail;

    public MailMenu(AppServices services, int messageId)
    {
        _services = services;
        _messageId = messageId;
    }

    protected override string Title => $"Mail #{_messageId}";
    protected override bool ShouldClose => _mail is null;

    protected override void Refresh() =>
        _mail = _services.Mail.OpenMail(_services.Session.RequireUser().Id, _messageId);

    protected override void RenderHeader()
    {
        if (_mail is null)
            return;

        Console.WriteLine();
        Console.WriteLine($"Od:      {_mail.Sender}");
        Console.WriteLine($"Za:      {string.Join(", ", _mail.Recipients)}");
        Console.WriteLine($"Datum:   {DateHelper.Format(_mail.SentAt)}");
        Console.WriteLine($"Naslov:  {_mail.Subject}");

        if (_mail.IsStarred)
            Writer.Warning("Označen");

        Console.WriteLine(new string('-', 50));
        Console.WriteLine(_mail.Body);
        Console.WriteLine(new string('-', 50));
    }

    protected override IReadOnlyDictionary<string, IMenuAction> BuildOptions() =>
        MailActionsFactory.Create(_services, _mail!);
}
