using System.Globalization;
using System.Text;

namespace FilePilot.SimpleConsoleApp.Presentation;

internal static class DisplayTextEscaper
{
    public static string Escape(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        StringBuilder? result = null;
        var segmentStart = 0;
        var index = 0;

        while (index < value.Length)
        {
            // Один символ Unicode может занимать две позиции в строке UTF-16.
            var length = char.IsSurrogatePair(value, index) ? 2 : 1;

            var escaped = value[index] switch
            {
                '\\' => @"\\",
                '\n' => @"\n",
                '\r' => @"\r",
                '\t' => @"\t",
                _ => null,
            };

            if (escaped is null && !NeedsEscaping(value, index))
            {
                index += length;
                continue;
            }

            // Создаём буфер только при первом символе, требующем экранирования.
            result ??= new StringBuilder(value.Length);
            result.Append(value, segmentStart, index - segmentStart);

            if (escaped is not null)
            {
                result.Append(escaped);
            }
            else
            {
                for (var i = 0; i < length; i++)
                {
                    result.Append(
                        CultureInfo.InvariantCulture,
                        $@"\u{(int)value[index + i]:X4}");
                }
            }

            index += length;
            segmentStart = index;
        }

        if (result is null)
            return value;

        return result
            .Append(value, segmentStart, value.Length - segmentStart)
            .ToString();
    }

    private static bool NeedsEscaping(string value, int index)
    {
        return char.GetUnicodeCategory(value, index) is
            UnicodeCategory.Control or
            UnicodeCategory.Format or
            UnicodeCategory.LineSeparator or
            UnicodeCategory.ParagraphSeparator or
            UnicodeCategory.Surrogate;
    }
}
