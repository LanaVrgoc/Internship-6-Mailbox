using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Lists;

public class ShowListsAction : IMenuAction
{
    private readonly IMailboxListService _mailboxListService;

    public ShowListsAction(IMailboxListService mailboxListService)
    {
        _mailboxListService = mailboxListService;
    }

    public string Description => "Show mailbox lists";

    public bool Execute()
    {
        var lists = _mailboxListService.GetActiveLists().ToList();

        if (lists.Count == 0)
            Writer.Info("No active mailbox lists");

        foreach (var list in lists)
        {
            var listWithItems = _mailboxListService.GetListWithItems(list.Id);

            if (listWithItems is null)
                continue;

            var doneCount = listWithItems.Items.Count(i => i.IsComplete);
            var notDoneCount = listWithItems.Items.Count - doneCount;

            Writer.Info($"\n{listWithItems.Name} (done: {doneCount}, not done: {notDoneCount})");

            if (listWithItems.Items.Count == 0)
            {
                Writer.Info("Mailbox list has no items");
                continue;
            }

            foreach (var item in listWithItems.Items)
            {
                var status = item.IsComplete ? "[x]" : "[ ]";
                Writer.Info($"{status} {item.Title}");

                if (item.Description is not null)
                    Writer.Info($"Description: {item.Description}");

                if (item.DueDate is not null)
                    Writer.Info($"Due: {item.DueDate.Value.ToLocalTime().ToString(DateHelper.DateFormat)}");
            }
        }

        Reader.PressAnyKey();
        return false;
    }
}
