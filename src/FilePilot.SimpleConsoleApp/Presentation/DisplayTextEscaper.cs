using System.Globalization;
using System.Text;

namespace FilePilot.SimpleConsoleApp.Presentation;

internal static class DisplayTextEscaper
{
    public static string Escape(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = new StringBuilder();
        var index = 0;

        while (index < value.Length)
        {
            // Один символ Unicode может занимать две позиции в строке UTF-16.
            var length = char.IsSurrogatePair(value, index) ? 2 : 1;

            switch (value[index])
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
                    if (NeedsEscaping(value, index))
                    {
                        for (var i = 0; i < length; i++)
                        {
                            result.Append(
                                CultureInfo.InvariantCulture,
                                $@"\u{(int)value[index + i]:X4}");
                        }
                    }
                    else
                    {
                        result.Append(value, index, length);
                    }
                    break;
            }

            index += length;
        }

        return result.ToString();
    }

    private static bool NeedsEscaping(string value, int index)
    {
        var category = char.GetUnicodeCategory(value, index);
        return category == UnicodeCategory.Control ||
               category == UnicodeCategory.Format ||
               category == UnicodeCategory.LineSeparator ||
               category == UnicodeCategory.ParagraphSeparator ||
               category == UnicodeCategory.Surrogate;
    }
}
