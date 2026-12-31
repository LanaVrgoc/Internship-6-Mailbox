using Mailbox.Data.Enums;

namespace Mailbox.Presentation.Helpers;

public static class TextFormatter
{
    public static string Mails(int count) => $"{count} {Declension(count, "mail", "maila", "mailova")}";

    public static string Unread(int count) =>
        $"{count} {Declension(count, "nepročitan", "nepročitana", "nepročitanih")}";

    public static string Role(UserRole role) => role == UserRole.Admin ? "Admin" : "Korisnik";

    private static string Declension(int n, string one, string few, string many)
    {
        var lastTwo = n % 100;
        var last = n % 10;

        if (last == 1 && lastTwo != 11)
            return one;

        if (last is >= 2 and <= 4 && lastTwo is < 12 or > 14)
            return few;

        return many;
    }
}
