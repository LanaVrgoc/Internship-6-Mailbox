namespace Mailbox.Data.Entities;

public class MailboxItem : BaseEntity
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsComplete { get; set; }

    public DateTime? DueDate { get; set; }

    public int MailboxItemId { get; set; }
    public MailboxList MailboxList { get; set; } = null!;
}
