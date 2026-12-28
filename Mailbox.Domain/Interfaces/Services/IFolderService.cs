using Mailbox.Data.Entities;
using Mailbox.Domain.Models;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Interfaces.Services;

public interface IFolderService
{
    List<FolderSummary> GetFolderSummaries(int userId);
    List<Folder> GetFoldersForMove(int userId);
    ResponseResult ValidateNewFolder(int userId, string name);
    ResponseResult CreateFolder(int userId, string name);
    ResponseResult FindDeletableFolder(int userId, string name, out Folder? folder);
    ResponseResult DeleteFolder(int userId, int folderId);
}
