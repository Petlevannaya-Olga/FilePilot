using System.Buffers;
using System.Globalization;
using System.Text;

namespace FilePilot.Core.Output;

public static class DisplayTextEscaper
{
    public static string Escape(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        StringBuilder? result = null;
        var index = 0;
        var segmentStart = 0;

        while (index < value.Length)
        {
            var status = Rune.DecodeFromUtf16(value.AsSpan(index), out Rune rune, out int consumed);

            var invalid = status != OperationStatus.Done;
            if (invalid)
                consumed = 1;

            if (invalid || NeedsEscaping(rune))
            {
                result ??= new StringBuilder(value.Length);
                result.Append(value.AsSpan(segmentStart, index - segmentStart));
                AppendEscaped(result, value.AsSpan(index, consumed));
                segmentStart = index + consumed;
            }

            index += consumed;
        }

        if (result is null)
            return value;

        result.Append(value.AsSpan(segmentStart));
        return result.ToString();
    }

    private static bool NeedsEscaping(Rune rune)
    {
        return rune.Value == '\\' ||
               Rune.GetUnicodeCategory(rune) is
                   UnicodeCategory.Control or
                   UnicodeCategory.Format or
                   UnicodeCategory.LineSeparator or
                   UnicodeCategory.ParagraphSeparator;
    }

    private static void AppendEscaped(
        StringBuilder result, ReadOnlySpan<char> characters)
    {
        foreach (var character in characters)
        {
            switch (character)
            {
                case '\\':
                    result.Append(@"\\");
                    break;
                case '\n':
                    result.Append(@"\n");
                    break;
                case '\r':
                    result.Append(@"\r");
                    break;
                case '\t':
                    result.Append(@"\t");
                    break;
                default:
                    result.Append(@"\u");
                    result.Append(((int)character).ToString(
                        "X4", CultureInfo.InvariantCulture));
                    break;
            }
        }
    }
}
