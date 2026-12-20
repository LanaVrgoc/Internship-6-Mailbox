using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Items;

public class CompleteItemAction : IMenuAction
{
    private readonly IMailboxListService _mailboxListService;
    private readonly int _listId;

    public CompleteItemAction(IMailboxListService mailboxListService, int listId)
    {
        _mailboxListService = mailboxListService;
        _listId = listId;
    }

    public string Description => "Complete item";

    public bool Execute()
    {
        var items = _mailboxListService.GetListWithItems(_listId)?.Items.Where(i => !i.IsComplete).ToList();
        if (items is null || items.Count == 0)
        {
            Writer.Info("No incomplete items");
            Reader.PressAnyKey();
            return false;
        }

        for (var i = 0; i < items.Count; i++)
            Writer.Info($"{i + 1} - {items[i].Title}");

        var number = Reader.ReadInt("Item number: ");
        if (number is null || !Validator.IsInRange(number.Value, 1, items.Count))
        {
            Writer.Error("Invalid item number");
            Reader.PressAnyKey();
            return false;
        }

        var chosenItem = items[number.Value - 1];

        var responseResult = _mailboxListService.CompleteItem(_listId, chosenItem.Id);

        Writer.Result(responseResult);

        Reader.PressAnyKey();
        return false;
    }
}
