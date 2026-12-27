using Mailbox.Domain.Validation;
using Mailbox.Data.Entities;

namespace Mailbox.Presentation.Actions.Auth
{
    internal class LoginUser
    {
        public static void Execute(List<User> users)
        {
            //Console.Clear();
            Console.WriteLine("Login User");
            Console.WriteLine("---------");
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? string.Empty;
            if (!EmailValidator.IsValidEmail(email))
            {
                Console.WriteLine("Invalid email address.");
                return;
            }
            Console.Write("Password: ");
            string password = Console.ReadLine() ?? string.Empty;
            var user = users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                Console.WriteLine($"Welcome, {user.FirstName} {user.LastName}!");
            }
            else
            {
                Console.WriteLine("Invalid email or password.");
            }
        }
    }
}
