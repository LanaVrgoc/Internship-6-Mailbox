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
}
