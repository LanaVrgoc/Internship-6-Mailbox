using Mailbox.Domain.Factories;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus;

public class MainMenu
{
    private readonly AppServices _services;

    public MainMenu(AppServices services)
    {
        _services = services;
    }


}
