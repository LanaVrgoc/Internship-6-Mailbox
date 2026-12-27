namespace Mailbox.Data.Entities;

public class MailboxItem : BaseEntity
{
    public bool IsRead { get; set; }
    public bool IsStarred { get; set; }

    public int MessageId { get; set; }
    public Message Message { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int FolderId { get; set; }
    public Folder Folder { get; set; } = null!;
}
