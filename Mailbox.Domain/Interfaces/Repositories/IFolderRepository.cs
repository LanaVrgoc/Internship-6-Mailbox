using Mailbox.Data.Entities;
using Mailbox.Data.Enums;
using Mailbox.Domain.Enums;
using Mailbox.Domain.Models;

namespace Mailbox.Domain.Interfaces.Repositories;

public interface IFolderRepository
{
    List<Folder> GetByUser(int userId);
    List<FolderSummary> GetSummaries(int userId);
    Folder? GetById(int userId, int folderId);
    bool NameExists(int userId, string name);
    Dictionary<int, int> GetSystemFolderIds(IEnumerable<int> userIds, FolderType type);

    ResponseResultType Add(Folder folder);
    ResponseResultType DeleteCustomFolder(int userId, int folderId);
}
