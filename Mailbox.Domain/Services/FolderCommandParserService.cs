using System.Text.RegularExpressions;
using Mailbox.Domain.Models;

namespace Mailbox.Domain.Services;

public static class FolderCommandParser
{
    private static readonly Regex Pattern = new(
        @"^\s*(?<cmd>stvori|izbriši|izbrisi)\s+mapu\s+(?:'(?<name>[^']+)'|""(?<name>[^""]+)""|(?<name>\S.*?))\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static bool TryParse(string input, out FolderCommand? command, out string? error)
    {
        command = null;
        error = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            error = "Komanda ne smije biti prazna.";
            return false;
        }

        var match = Pattern.Match(input);
        if (!match.Success)
        {
            error = "Nepoznata komanda. Dostupne komande: stvori mapu 'ime mape', izbriši mapu 'ime mape'.";
            return false;
        }

        var kind = match.Groups["cmd"].Value.Equals("stvori", StringComparison.OrdinalIgnoreCase)
            ? FolderCommandKind.Create
            : FolderCommandKind.Delete;

        command = new FolderCommand(kind, match.Groups["name"].Value.Trim());
        return true;
    }
}
