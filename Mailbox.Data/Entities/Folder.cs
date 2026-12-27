using Mailbox.Data.Constants;
using Mailbox.Data.Enums;

namespace Mailbox.Data.Entities;
internal class Folder : BaseEntity
{
    public string Name { get; set; } = null!;
    public FolderType Type { get; set; } = FolderType.Custom;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public bool IsSystem => Type != FolderType.Custom;
    public Folder(string name, FolderType type)
    {
        Name = name;
        Type = type;
    }
    public static string GetSystemName(FolderType type) => type switch
    {
        FolderType.Inbox => FolderNames.Inbox,
        FolderType.Sent => FolderNames.Sent,
        FolderType.Starred => FolderNames.Starred,
        FolderType.Trash => FolderNames.Trash,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Nije sistemska mapa.")
    };
    public static Folder CreateSystem(FolderType type) => new Folder(GetSystemName(type), type);
    public static Folder CreateCustom(int userId, string name) =>
        new Folder(name.Trim(), FolderType.Custom)
        {
            UserId = userId
        };
}
