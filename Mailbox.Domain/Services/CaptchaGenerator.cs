using System.Security.Cryptography;

namespace Mailbox.Domain.Services;

public static class CaptchaGenerator
{
    private const string Letters = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz";
    private const string Digits = "23456789";
    private const string Specials = "!@#$%&*?+=";
    public static string Generate(int length = 5)
    {
        if (length < 3)
            throw new ArgumentOutOfRangeException(nameof(length), "Captcha mora imati barem 3 znaka.");

        var all = Letters + Digits + Specials;
        var chars = new List<char> { Pick(Letters), Pick(Digits), Pick(Specials) };

        while (chars.Count < length)
            chars.Add(Pick(all));

        return new string(chars.OrderBy(_ => RandomNumberGenerator.GetInt32(int.MaxValue)).ToArray());
    }

    private static char Pick(string source) => source[RandomNumberGenerator.GetInt32(source.Length)];
}
