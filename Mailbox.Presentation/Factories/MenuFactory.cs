using Mailbox.Domain.Factories;
using Mailbox.Domain.Models;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories;

public static class MenuFactory
{
    private static AppServices _services = null!;

    public static void Initialize(AppServices services)
    {
        _services = services;
    }

    public static BaseMenu CreateStartMenu() =>
        new StartMenu(_services);
    public static BaseMenu CreateMainMenu() =>
        new MainMenu(_services);

    public static BaseMenu CreateMailMenu(int messageId) =>
        new MailMenu(_services, messageId);

    public static MoveMailMenu CreateMoveMailMenu(MailDetails mail) =>
        new(_services, mail);
}
