using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Lists;

public class CreateListAction : IMenuAction
{
    private readonly IMailboxListService _mailboxListService;

    public CreateListAction(IMailboxListService mailboxListService)
    {
        _mailboxListService = mailboxListService;
    }

    public string Description => "Create list";

    public bool Execute()
    {
        var name = Reader.ReadInput("List name: ");
        var result = _mailboxListService.CreateList(name);

        Writer.Result(result);

        Reader.PressAnyKey();
        return false;
    }
}
