using Mailbox.Data.Entities;
using Mailbox.Domain.Factories;
using Mailbox.Presentation.Helpers;

namespace Mailbox.Presentation.Actions.Mails;

public enum ComposeResult
{
    Sent,
    Declined,
    Exit
}
public record ReplyInfo(int ParentMessageId, string RecipientDisplay, string Subject);
public static class ComposeMailFlow
{
    public static ComposeResult Run(AppServices services, ReplyInfo? reply = null)
    {
        var user = services.Session.RequireUser();

        Console.Clear();
        Writer.Title(reply is null ? "Novi mail" : "Odgovor na mail");
        Console.WriteLine();

        var recipientIds = new List<int>();

        if (reply is null)
        {
            var recipients = new List<User>();

            var recipientsInput = Reader.ReadValidated("Primatelji (odvojeni zarezom): ", input =>
            {
                var result = services.Mail.ValidateRecipients(user.Id, input, out var found);
                if (result.IsSuccess)
                    recipients = found;

                return result;
            });
            if (recipientsInput is null)
                return ComposeResult.Exit;

            recipientIds = recipients.Select(r => r.Id).ToList();
        }
        else
        {
            Console.WriteLine($"Primatelj: {reply.RecipientDisplay}");
        }

        string subject;

        if (reply is null)
        {
            var subjectInput = Reader.ReadValidated("Naslov: ", services.Mail.ValidateSubject);
            if (subjectInput is null)
                return ComposeResult.Exit;

            subject = subjectInput;
        }
        else
        {
            subject = reply.Subject;
            Console.WriteLine($"Naslov: {subject}");
        }
        string? body = null;

        while (body is null)
        {
            Console.WriteLine();
            Console.WriteLine("Tekst maila (prazan red, tj. samo Enter, završava unos):");

            var lines = new List<string>();
            while (true)
            {
                var line = Console.ReadLine();
                if (line is null)
                    return ComposeResult.Exit;

                if (line.Length == 0)
                    break;

                lines.Add(line);
            }

            var text = string.Join(Environment.NewLine, lines);
            var validation = services.Mail.ValidateBody(text);

            if (!validation.IsSuccess)
            {
                Writer.Error(validation.Message);
                continue;
            }

            body = text;
        }
        Console.WriteLine();

        var sendResult = reply is null
            ? services.Mail.SendMail(user.Id, recipientIds, subject, body)
            : services.Mail.ReplyToMail(user.Id, reply.ParentMessageId, body);

        Writer.Result(sendResult);
        Reader.PressAnyKey();

        return sendResult.IsSuccess ? ComposeResult.Sent : ComposeResult.Declined;
    }
}
