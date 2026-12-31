using Mailbox.Data.Enums;
using Mailbox.Domain.Factories;
using Mailbox.Domain.Models;
using Mailbox.Domain.Services;
using Mailbox.Domain.Validation;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails;
public class MyMailsAction : IMenuAction
{
    private readonly AppServices _services;

    public MyMailsAction(AppServices services)
    {
        _services = services;
    }

    public string Description => "Moji mailovi";

    public bool Execute()
    {
        var user = _services.Session.RequireUser();
        string? notice = null;
        var noticeIsError = false;

        while (true)
        {
            var summaries = _services.Folders.GetFolderSummaries(user.Id);

            Console.Clear();
            Writer.Title("Moji mailovi");

            for (var i = 0; i < summaries.Count; i++)
                Console.WriteLine($"{i + 1}. {Describe(summaries[i])}");

            Console.WriteLine();
            Writer.Hint("Mapa se bira upisom rednog broja. K = prozor za komande (stvori/izbriši mapu). 0 = povratak.");

            if (notice is not null)
            {
                Console.WriteLine();
                if (noticeIsError)
                    Writer.Error(notice);
                else
                    Writer.Success(notice);

                notice = null;
            }

            Console.WriteLine();
            var input = Reader.ReadInput("Odabir > ");

            if (input == "0")
                return false;

            if (int.TryParse(input, out var number) && Validator.IsInRange(number, 1, summaries.Count))
            {
                new ShowFolderAction(_services, summaries[number - 1].Folder).Execute();
                continue;
            }

            notice = $"Neispravan unos '{input}'. Upiši redni broj mape od 1 do {summaries.Count}, K ili 0.";
            noticeIsError = true;
        }
    }

    private static string Describe(FolderSummary summary)
    {
        var text = $"{summary.Folder.Name} ({TextFormatter.Mails(summary.TotalCount)}";

        if (summary.Folder.Type == FolderType.Inbox)
            text += $", {TextFormatter.Unread(summary.UnreadCount)}";

        return text + ")";
    }
    private (string? Message, bool IsError) RunCommandWindow(int userId)
    {
        Console.WriteLine();
        Writer.Info("+----------------------- KOMANDE -----------------------+");
        Writer.Info("|  stvori mapu 'ime mape'                               |");
        Writer.Info("|  izbriši mapu 'ime mape'                              |");
        Writer.Info("+-------------------------------------------------------+");

        var line = Reader.ReadInput("Komanda > ");
        if (line.Length == 0)
            return (null, false);

        if (!FolderCommandParser.TryParse(line, out var command, out var error))
            return (error, true);

        if (command!.Kind == FolderCommandKind.Create)
        {
            var validation = _services.Folders.ValidateNewFolder(userId, command.FolderName);
            if (!validation.IsSuccess)
                return (validation.Message, true);

            if (!Reader.Confirm($"Stvoriti mapu '{command.FolderName}'?"))
                return ("Stvaranje mape je otkazano.", true);

            var created = _services.Folders.CreateFolder(userId, command.FolderName);
            return (created.Message, !created.IsSuccess);
        }

        var found = _services.Folders.FindDeletableFolder(userId, command.FolderName, out var folder);
        if (!found.IsSuccess)
            return (found.Message, true);

        Writer.Warning("Svi mailovi iz mape bit će premješteni u Smeće.");
        if (!Reader.Confirm($"Izbrisati mapu '{folder!.Name}'?"))
            return ("Brisanje mape je otkazano.", true);

        var deleted = _services.Folders.DeleteFolder(userId, folder.Id);
        return (deleted.Message, !deleted.IsSuccess);
    }
}
