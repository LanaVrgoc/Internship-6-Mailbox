using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus;

public abstract class BaseMenu
{
    protected abstract string Title { get; }
    protected abstract IReadOnlyDictionary<string, IMenuAction> BuildOptions();
    protected virtual bool AllowEscape => true;
    protected virtual bool IsRoot => false;

    protected virtual bool ShouldClose => false;
    protected virtual void Refresh() { }
    protected virtual void RenderHeader() { }

    public void Run()
    {
        var options = BuildOptions();

        while (true)
        {
            //Console.Clear();
            Console.WriteLine($"=== {Title} ===");

            foreach (var (key, action) in options)
                Console.WriteLine($"{key} - {action.Description}");

            var choice = Reader.ReadInput("Select an option: ");

            if (!options.TryGetValue(choice, out var selectedAction))
            {
                Writer.Error($"Invalid option {choice}");
                Reader.PressAnyKey();
                continue;
            }

            if (selectedAction.Execute())
                return;
        }
    }
}
