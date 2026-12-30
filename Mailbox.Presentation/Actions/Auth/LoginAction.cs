using Mailbox.Domain.Factories;
using Mailbox.Domain.Validation;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Auth
{
    public class LoginAction : IMenuAction
    {
        private readonly AppServices _services;
        public LoginAction(AppServices services)
        {
            _services = services;
        }
        public string Description => "Login";
        public bool Execute()
        {
            //Console.Clear();
            Console.WriteLine("Prijava");
            Console.WriteLine("---------");
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? string.Empty;
            if (!EmailValidator.IsValidEmail(email))
            {
                Console.WriteLine("Netocno unesen email");
                return false;
            }
            Console.Write("Lozinka: ");
            string password = Console.ReadLine() ?? string.Empty;

            if (!PasswordValidator.IsValidPassword(password))
            {
                Console.WriteLine("Netocno unesena lozinka");
                return false;
            }

            var result = _services.Auth.Login(email, password);
            Writer.Result(result);
            return true;
        }
    }
}
