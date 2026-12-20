using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Lists;

public class DeleteListAction : IMenuAction
{
    private readonly IMailboxListService _mailboxListService;

    public DeleteListAction(IMailboxListService mailboxListService)
    {
        _mailboxListService = mailboxListService;
    }

    public string Description => "Delete list";

    public bool Execute()
    {
        var lists = _mailboxListService.GetActiveLists().ToList();
        if (lists.Count == 0)
        {
            Writer.Info("No active lists");
            Reader.PressAnyKey();
            return false;
        }

        for (var i = 0; i < lists.Count; i++)
            Writer.Info($"{i + 1} - {lists[i].Name}");

        var number = Reader.ReadInt("List number: ");
        if (number is null || !Validator.IsInRange(number.Value, 1, lists.Count))
        {
            Writer.Error("Invalid list number");
            Reader.PressAnyKey();
            return false;
        }

        var chosenList = lists[number.Value - 1];

        if (!Reader.Confirm($"Delete list '{chosenList.Name}'?"))
        {
            Writer.Info("Cancelled");
            Reader.PressAnyKey();
            return false;
        }

        var responseResult = _mailboxListService.DeleteList(chosenList.Id);

        Writer.Result(responseResult);

        Reader.PressAnyKey();
        return false;
    }
}