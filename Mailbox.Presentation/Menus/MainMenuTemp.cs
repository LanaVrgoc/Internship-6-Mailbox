using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Interfaces;
using System.Threading.Channels;

namespace Mailbox.Presentation.Menus;

public class MainMenuTemp
{
    public void Show()
    {
        Console.Clear();
        Console.WriteLine("Main Menu");
        Console.WriteLine("---------");
        Console.WriteLine("1. Moji mailovi");
        Console.WriteLine("2. Novi mail");
        Console.WriteLine("3. Postavke profila");
        Console.WriteLine("4. Odjava");
        Console.Write("Select an option: ");
        string option = Console.ReadLine() ?? string.Empty;
        switch (option)
        {
            case "1":
                Console.WriteLine("Moji mailovi");
                break;
            case "2":
                Console.WriteLine("Novi mail");
                break;
            case "3":
                Console.WriteLine("Postavke profila");
                break;
            case "4":
                Console.WriteLine("Odjava");
                break;
            default:
                Console.WriteLine("Invalid option. Press any key to try again.");
                Console.ReadKey();
                Show();
                break;
        }
    }
}
