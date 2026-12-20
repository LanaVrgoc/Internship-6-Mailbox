using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus;

public class MainMenu : BaseMenu
{
    private readonly IMailboxListService _mailboxListService;

    public MainMenu(IMailboxListService mailboxListService)
    {
        _mailboxListService = mailboxListService;
    }

    protected override string Title => "Mailbox";

    protected override Dictionary<string, IMenuAction> BuildOptions() =>
        MailboxListActionsFactory.Create(_mailboxListService);
}
