using System.Globalization;
namespace FilePilot.CommandLine.Conversion;
public static class ArgumentConverters
{
    public static int ToNumber(string value) => int.Parse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
    public static string ToText(string value) => value;
}
