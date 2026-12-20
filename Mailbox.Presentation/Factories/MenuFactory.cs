using Mailbox.Presentation.Menus;
using Mailbox.Domain.Interfaces.Services;

namespace Mailbox.Presentation.Factories;

public static class MenuFactory
{
    private static IMailboxListService _mailboxListService = null!;

    public static void Initialize(IMailboxListService mailboxListService)
    {
        _mailboxListService = mailboxListService;
    }

    public static BaseMenu CreateMainMenu() =>
        new MainMenu(_mailboxListService);

    public static BaseMenu CreateListMenu(int listId) =>
        new ListMenu(_mailboxListService, listId);
}
