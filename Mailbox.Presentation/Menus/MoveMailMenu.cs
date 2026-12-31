using Mailbox.Domain.Factories;
using Mailbox.Domain.Models;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus;
public class MoveMailMenu : BaseMenu
{
    private readonly AppServices _services;
    private readonly MailDetails _mail;

    public MoveMailMenu(AppServices services, MailDetails mail)
    {
        _services = services;
        _mail = mail;
    }

    public bool MailLeftFolder { get; private set; }

    protected override string Title => "Premjesti u mapu";

    protected override void RenderHeader()
    {
        Console.WriteLine();
        Writer.Hint($"Mail #{_mail.Id}: {_mail.Subject}");
    }

    protected override IReadOnlyDictionary<string, IMenuAction> BuildOptions() =>
        MoveMailActionsFactory.Create(_services, _mail, () => MailLeftFolder = true);
}
