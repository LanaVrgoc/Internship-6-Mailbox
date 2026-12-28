namespace Mailbox.Data.Entities;

public class MessageRecipient
{
    public int MessageId { get; set; }
    public Message Message { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
