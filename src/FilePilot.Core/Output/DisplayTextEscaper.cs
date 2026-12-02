using System.Globalization;
using System.Text;

namespace FilePilot.Core.Output;

public static class DisplayTextEscaper
{
    public static string Escape(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = new StringBuilder();

        for (var i = 0; i < value.Length; i++)
        {
            var character = value[i];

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
                    var isPair = char.IsSurrogatePair(value, i);

                    if (NeedsEscaping(value, i))
                    {
                        result.Append($@"\u{(int)character:X4}");
                        if (isPair)
                            result.Append($@"\u{(int)value[++i]:X4}");
                    }
                    else
                    {
                        result.Append(character);
                        if (isPair)
                            result.Append(value[++i]);
                    }
                    break;
            }
        }

        return result.ToString();
    }

    private static bool NeedsEscaping(string value, int index)
    {
        return char.GetUnicodeCategory(value, index) is
            UnicodeCategory.Control or UnicodeCategory.Format or
            UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator or
            UnicodeCategory.Surrogate;
    }
}
