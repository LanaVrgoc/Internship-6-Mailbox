using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus;

public class ListMenu : BaseMenu
{
    private readonly IMailboxListService _mailboxListService;
    private readonly int _listId;

    public ListMenu(IMailboxListService mailboxListService, int listId)
    {
        _mailboxListService = mailboxListService;
        _listId = listId;
    }

    protected override string Title => _mailboxListService.GetListWithItems(_listId)?.Name ?? "List";

    protected override Dictionary<string, IMenuAction> BuildOptions() =>
        MailboxListItemActionsFactory.Create(_mailboxListService, _listId);
}
