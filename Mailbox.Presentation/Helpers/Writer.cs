using Mailbox.Domain.Validation;

namespace Mailbox.Presentation.Helpers;

public static class Writer
{

    public static void Line(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
    public static void Info(string message) => Line(message, ConsoleColor.Cyan);

    public static void Success(string message) => Line(message, ConsoleColor.Green);

    public static void Error(string message) => Line(message, ConsoleColor.Red);

    public static void Warning(string message) => Line(message, ConsoleColor.Yellow);

    public static void Hint(string message) => Line(message, ConsoleColor.DarkGray);

    public static void Title(string title)
    {
        Info(title);
        Info(new string('=', Math.Max(title.Length, 24)));
    }

    public static void Result(ResponseResult result)
    {
        if (result.IsSuccess)
            Success(result.Message);
        else
            Error(result.Message);
    }
}
