using System.Text;
using Mailbox.Data;
using Mailbox.Domain.Factories;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Helpers;

namespace Mailbox.Presentation
{
    internal class Program
    {
        //static public List<User> users = new List<User>();
        static void Main()
        {
            Console.Clear();
            Console.WriteLine("PROBA");
            AppServices services = null;

            MenuFactory.Initialize(services);

            while (true)
            {
                MenuFactory.CreateStartMenu().Run();
                if (!services.Session.IsLoggedIn)
                    break;
            }
        }
        
    }
}
