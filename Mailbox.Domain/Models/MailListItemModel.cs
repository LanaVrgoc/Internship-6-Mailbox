using Mailbox.Data.Enums;

namespace Mailbox.Domain.Models;

public class MailDetails
{
    public int Id { get; init; }
    public string Sender { get; init; }
    public int SenderId { get; init; }
    public IReadOnlyList<string> Recipients { get; init; }
    public DateTime SentAt { get; init; }
    public string Subject { get; init; }
    public string Body { get; init; }
    public FolderType FolderType { get; init; }
    public bool IsStarred { get; init; }
    public bool CanReply { get; init; }

    public MailDetails(int id, string sender, int senderId, IReadOnlyList<string> recipients, DateTime sentAt,
                       string subject, string body, FolderType folderType, bool isStarred, bool canReply)
    {
        Id = id;
        Sender = sender;
        SenderId = senderId;
        Recipients = recipients;
        SentAt = sentAt;
        Subject = subject;
        Body = body;
        FolderType = folderType;
        IsStarred = isStarred;
        CanReply = canReply;
    }
}
