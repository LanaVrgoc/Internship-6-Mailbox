namespace Mailbox.Domain.Validation;

public class PasswordValidator
{
    public static bool IsValidPassword(string password)
    {
        if (password.Length > 8)
        {
            Console.WriteLine("length");
            return false;
        }
        if (!password.Any(char.IsLetter))
        {
            Console.WriteLine("letter");
            return false;
        }
        if (!password.Any(char.IsDigit))
        {
            Console.WriteLine("digit");
            return false;
        }
        return true;
    }
}
