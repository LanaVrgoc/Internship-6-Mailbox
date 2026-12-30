namespace Mailbox.Domain.Validation;

public abstract class EmailValidator : Validator
{
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
            return false;
        string[] parts = email.Split('@', '.');
        string localPart = parts[0];
        string domainPart = parts[1];
        string tldPart = parts[2];

        if(localPart.Count() < 1 || domainPart.Count() < 2 || tldPart.Count() < 3)
            return false;

        return true;
    }

    public static bool IsUniqueEmail(string email, IEnumerable<string> existingEmails)
    {
        return !existingEmails.Contains(email);
    }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

}
