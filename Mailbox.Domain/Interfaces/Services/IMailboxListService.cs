using Mailbox.Domain.Validation;
using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Services;

public interface IMailboxListService
{
    ResponseResult CreateList(string name);
    IEnumerable<MailboxList> GetActiveLists();
    MailboxList? GetListWithItems(int listId);
    ResponseResult ArchiveList(int listId);
    ResponseResult DeleteList(int listId);

    ResponseResult AddItem(int listId, string title, string? description, DateTime? dueDate);
    ResponseResult CompleteItem(int listId, int itemId);
}
