using Mailbox.Data.Entities;

namespace Mailbox.Domain.Models;

public class FolderSummary
{
    public Folder Folder { get; init; }
    public int TotalCount { get; init; }
    public int UnreadCount { get; init; }

    public FolderSummary(Folder folder, int totalCount, int unreadCount)
    {
        Folder = folder;
        TotalCount = totalCount;
        UnreadCount = unreadCount;
    }
}