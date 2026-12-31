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

    public MenuOptions AddOptionIf(string key, bool condition, IMenuAction action) =>
        condition ? AddOption(key, action) : this;

    public IReadOnlyDictionary<string, IMenuAction> Build() => _options;
}
