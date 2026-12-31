using Mailbox.Domain.Factories;
using Mailbox.Domain.Models;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails;

public class ReplyMailAction : IMenuAction
{
    private readonly AppServices _services;
    private readonly MailDetails _mail;

    public ReplyMailAction(AppServices services, MailDetails mail)
    {
        _services = services;
        _mail = mail;
    }

    public string Description => "Odgovori";

    public bool Execute()
    {
        var reply = new ReplyInfo(_mail.Id, _mail.Sender, _services.Mail.BuildReplySubject(_mail.Subject));
        var result = ComposeMailFlow.Run(_services, reply);

        return result == ComposeResult.Sent;
    }
}
