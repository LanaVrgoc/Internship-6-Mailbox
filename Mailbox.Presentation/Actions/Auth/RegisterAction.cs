using Mailbox.Domain.Factories;
using Mailbox.Domain.Services;
using Mailbox.Domain.Validation;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Items
{
    public class RegisterAction : IMenuAction
    {
        private readonly AppServices _services;

        public RegisterAction(AppServices services)
        {
            _services = services;
        }
        public string Description => "Registracija";
        public bool Execute()
        {
            //Console.Clear();
            Console.WriteLine("Dodaj korisnika");
            Console.WriteLine("---------");
            Console.Write("Ime: ");
            string firstName = Console.ReadLine() ?? string.Empty;
            Console.Write("Prezime: ");
            string lastName = Console.ReadLine() ?? string.Empty;
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? string.Empty;
            if (!EmailValidator.IsValidEmail(email))
            {
                Console.WriteLine("Pogrešno unesen email");
                return false;
            }
            Console.Write("Lozinka: ");
            string password = Console.ReadLine() ?? string.Empty;
            if (!PasswordValidator.IsValidPassword(password))
            {
                Console.WriteLine("Pogrešno unesena lozinka");
                return false;
            }
            Console.Write("Potvrdite lozinku: ");
            string confirmPassword = Console.ReadLine() ?? string.Empty;
            if (password != confirmPassword)
            {
                Console.WriteLine("Lozinke se ne podudaraju.");
                return false;
            }
            var captcha =CaptchaGenerator.Generate();
            Console.WriteLine("Molimo unesite captcha: " + captcha);
            var captchaInput = Console.ReadLine() ?? string.Empty;
            if (captchaInput != captcha)
            {
                Console.WriteLine("Pogrešno unesen captcha.");
                return false;
            }

            var result = _services.Auth.Register(firstName, lastName, email, password, confirmPassword);
            Writer.Result(result);

            if (result.IsSuccess)
            {
                Console.WriteLine("Korisnik dodan uspješno!");
                Reader.PressAnyKey();
            }
            return false;
        }
    }
}
