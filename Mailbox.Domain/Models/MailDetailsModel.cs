namespace Mailbox.Domain.Models;

public class MailListItem
{
    public int Id { get; init; }
    public string Participants { get; init; }
    public string Subject { get; init; }
    public DateTime SentAt { get; init; }
    public bool IsRead { get; init; }
    public bool IsStarred { get; init; }

    public MailListItem(int id, string participants, string subject, DateTime sentAt, bool isRead, bool isStarred)
    {
        Id = id;
        Participants = participants;
        Subject = subject;
        SentAt = sentAt;
        IsRead = isRead;
        IsStarred = isStarred;
    }
}
