using Mailbox.Domain.Factories;
using Mailbox.Domain.Models;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Mails;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Factories;

public static class MoveMailActionsFactory
{
    public static IReadOnlyDictionary<string, IMenuAction> Create(AppServices services, MailDetails mail, Action onMoved)
    {
        var userId = services.Session.RequireUser().Id;
        var options = new MenuOptions();
        int optionNumber = 1;

        foreach (var folder in services.Folders.GetFoldersForMove(userId))
        {
            options.AddOption(optionNumber.ToString(), new MoveToFolderAction(services, mail, folder, onMoved));
            optionNumber++;
        }

        return options
            .AddOption("0", new ExitAction(services, "Odustani"))
            .Build();
    }
}
