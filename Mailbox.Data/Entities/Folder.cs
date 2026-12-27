using Mailbox.Data.Constants;
using Mailbox.Data.Enums;

namespace Mailbox.Data.Entities;
public class Folder : BaseEntity
{
    public string Name { get; set; } = null!;
    public FolderType Type { get; set; } = FolderType.Custom;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public bool IsSystem => Type != FolderType.Custom;
    public ICollection<MailboxItem> Items { get; set; } = [];
    public static string GetSystemName(FolderType type) => type switch
    {
        FolderType.Inbox => FolderNames.Inbox,
        FolderType.Sent => FolderNames.Sent,
        FolderType.Starred => FolderNames.Starred,
        FolderType.Trash => FolderNames.Trash,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Nije sistemska mapa.")
    };
    public static Folder CreateSystem(FolderType type) => new()
    {
        Name = GetSystemName(type),
        Type = type
    };

    public static Folder CreateCustom(int userId, string name) => new()
    {
        UserId = userId,
        Name = name.Trim(),
        Type = FolderType.Custom
    };
}
