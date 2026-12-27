using Mailbox.Data.Entities;
using Mailbox.Presentation.Actions.Auth;
using Mailbox.Presentation.Actions.Items;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation
{
    internal class Program
    {
        static public List<User> users = new List<User>();

        static void Main()
        {
            Console.Clear();
            Console.WriteLine("PROBA");

            RegisterUser.Execute(users);
            LoginUser.Execute(users);

            MainMenuTemp mainMenu = new MainMenuTemp();
            mainMenu.Show();
        }
        
    }
}
