using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus;

public class MenuOptions
{
    private readonly Dictionary<string, IMenuAction> _options = [];

    public MenuOptions AddOption(string key, IMenuAction action)
    {
        _options.Add(key, action);
        return this;
    }

    public Dictionary<string, IMenuAction> Build() => _options;
}
