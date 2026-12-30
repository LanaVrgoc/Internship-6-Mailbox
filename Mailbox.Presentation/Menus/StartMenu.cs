using Mailbox.Domain.Factories;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus;
public class StartMenu
{
    private readonly AppServices _services;

    public StartMenu(AppServices services)
    {
        _services = services;
    }
}
