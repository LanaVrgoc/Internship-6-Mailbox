using Mailbox.Domain.Factories;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus;

public class MainMenu : BaseMenu
{
    private readonly AppServices _services;

    public MainMenu(AppServices services)
    {
        _services = services;
    }

    protected override string Title
    {
        get
        {
            var user = _services.Session.RequireUser();
            return $"Glavni menu - {user.FirstName} {user.LastName} ({TextFormatter.Role(user.Role)})";
        }
    }
    protected override bool AllowEscape => false;

    protected override bool IsRoot => true;

    protected override IReadOnlyDictionary<string, IMenuAction> BuildOptions() =>
        MainMenuActionsFactory.Create(_services);
}
