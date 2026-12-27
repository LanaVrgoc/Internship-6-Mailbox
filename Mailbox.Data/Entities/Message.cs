namespace Mailbox.Data.Entities;

public class Message : BaseEntity
{
    public string Subject { get; set; } = null!;
    public string Body { get; set; } = null!;

    public int SenderId { get; set; }
    public User Sender { get; set; } = null!;
}