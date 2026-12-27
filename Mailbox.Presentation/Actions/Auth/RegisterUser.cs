using Mailbox.Domain.Validation;
using Mailbox.Data.Entities;
using Mailbox.Domain.Services;

namespace Mailbox.Presentation.Actions.Items
{
    public class RegisterUser
    {
        public static void Execute(List<User> users)
        {
            Console.Clear();
            Console.WriteLine("Add User");
            Console.WriteLine("---------");
            Console.Write("First Name: ");
            string firstName = Console.ReadLine() ?? string.Empty;
            Console.Write("Last Name: ");
            string lastName = Console.ReadLine() ?? string.Empty;
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? string.Empty;
            if (!EmailValidator.IsValidEmail(email))
            {
                Console.WriteLine("Invalid email address.");
                return;
            }
            Console.Write("Password: ");
            string password = Console.ReadLine() ?? string.Empty;
            Console.Write("Repeat password: ");
            string repeatPassword = Console.ReadLine() ?? string.Empty;
            if (password != repeatPassword)
            {
                Console.WriteLine("Passwords do not match.");
                return;
            }
            var captcha =CaptchaGenerator.Generate();
            Console.WriteLine("Please enter the captcha: " + captcha);
            var captchaInput = Console.ReadLine() ?? string.Empty;
            if (captchaInput != captcha)
            {
                Console.WriteLine("Invalid captcha.");
                return;
            }

            User user = new User(firstName, lastName, email, password);

            /*
            var validationResult = UserValidator.Validate(user);
            if (!validationResult.IsValid)
            {
                Console.WriteLine("User validation failed:");
                foreach (var error in validationResult.Errors)
                {
                    Console.WriteLine($"- {error}");
                }
                return;
            }

            */
            users.Add(user);
            Console.WriteLine("User added successfully!");

            user.PrintUser();
        }
    }
}
