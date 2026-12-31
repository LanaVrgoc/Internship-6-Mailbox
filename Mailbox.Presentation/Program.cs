using Mailbox.Data;
using Mailbox.Domain.Factories;
using Mailbox.Domain.Repositories;
using Mailbox.Domain.Services;
using Mailbox.Presentation.Factories;
using Mailbox.Presentation.Helpers;
using System.Text;

namespace Mailbox.Presentation
{
    internal class Program
    {
        //static public List<User> users = new List<User>();
        static void Main()
        {
            Console.Clear();
            Console.WriteLine("PROBA");

            var userSession = new UserSession();
            var userRepository = new InMemoryUserRepository();
            var authService = new AuthService(userRepository, userSession);
            var folderService = new FolderService(userRepository);
            var mailService = new MailService(userRepository);

            var services = new AppServices(userSession, authService, folderService, mailService);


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
