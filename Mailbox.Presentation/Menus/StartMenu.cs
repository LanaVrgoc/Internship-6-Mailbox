using Mailbox.Domain.Factories;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus;

public class StartMenu : BaseMenu
{
    private readonly AppServices _services;

    public StartMenu(AppServices services)
    {
        _services = services;
    }
    protected override string Title => "MAILBOX - Dobrodošli";
    protected override bool AllowEscape => false;
    protected override IReadOnlyDictionary<string, IMenuAction> BuildOptions() =>
        StartMenuActionsFactory.Create(_services);
}
