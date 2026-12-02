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
            var category = char.GetUnicodeCategory(value, i);
            var isPair = char.IsSurrogatePair(value, i);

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
                    if (category is UnicodeCategory.Control or UnicodeCategory.Format or
                        UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator or
                        UnicodeCategory.Surrogate)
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
}
