using System.Globalization;

namespace Mailbox.Presentation.Helpers;

public static class DateHelper
{
    public const string DateFormat = "yyyy-MM-dd HH:mm";

    public static bool TryParseDate(string input, out DateTime date) =>
        DateTime.TryParseExact(input, DateFormat, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeLocal | DateTimeStyles.AdjustToUniversal, out date);

    public static string Format(DateTime utc) => utc.ToLocalTime().ToString(DateFormat);
}
