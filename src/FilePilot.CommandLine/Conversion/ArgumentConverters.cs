using System.Globalization;
namespace FilePilot.CommandLine.Conversion;
public static class ArgumentConverters
{
    public static int Integer(string value) => int.Parse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
    public static string Text(string value) => value;
}
