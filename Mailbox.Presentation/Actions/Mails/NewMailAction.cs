using Mailbox.Domain.Factories;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails;

public class NewMailAction : IMenuAction
{
    private readonly AppServices _services;

    public NewMailAction(AppServices services)
    {
        _services = services;
    }

    public string Description => "Novi mail";

    public bool Execute()
    {
        ComposeMailFlow.Run(_services);
        return false;
    }
}
