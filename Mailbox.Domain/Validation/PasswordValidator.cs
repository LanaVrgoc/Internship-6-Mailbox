namespace Mailbox.Domain.Validation;

public class PasswordValidator
{
    public static bool IsValidPassword(string password)
    {
        if (password.Length < 8)
            return false;
        if (!password.Any(char.IsLetter))
            return false;
        if (!password.Any(char.IsDigit))
            return false;
        return true;
    }
}
