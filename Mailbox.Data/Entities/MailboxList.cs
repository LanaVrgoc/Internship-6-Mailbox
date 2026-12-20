namespace Mailbox.Data.Entities;

public class MailboxList : BaseEntity
{
    public string Name { get; set; } = null!;
    public bool IsArchived { get; set; }

    public ICollection<MailboxItem> Items { get; set; } = [];
}
