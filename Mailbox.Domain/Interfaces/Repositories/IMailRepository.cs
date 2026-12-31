using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;

namespace Mailbox.Domain.Interfaces.Repositories;

public interface IMailRepository
{
    List<MailboxItem> GetFolderItems(int userId, Folder folder);

    MailboxItem? GetItem(int userId, int messageId);

    ResponseResultType Add(Message message);
    ResponseResultType MarkAsRead(int userId, int messageId);
    ResponseResultType SetStarred(int userId, int messageId, bool starred);
    ResponseResultType MoveToFolder(int userId, int messageId, int folderId);
    ResponseResultType DeleteItem(int userId, int messageId);
}
