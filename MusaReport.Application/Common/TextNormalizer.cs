using System.Globalization;

namespace MusaReport.Application.Common;

public static class TextNormalizer
{
    private static readonly TextInfo TextInfo = new CultureInfo("es-CO").TextInfo;

    public static string NormalizeName(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        var cleaned = input.Trim().ToLowerInvariant();
        return TextInfo.ToTitleCase(cleaned);
    }

    public static string? NormalizeOptionalName(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        return NormalizeName(input);
    }
}