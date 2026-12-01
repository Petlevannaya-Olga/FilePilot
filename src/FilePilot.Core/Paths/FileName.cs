using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Paths;

public sealed record FileName
{
    public string Value { get; }

    private FileName(string value)
    {
        Value = value;
    }

    public static FileName Parse(string? value)
    {
        if (string.IsNullOrEmpty(value) ||
            value is "." or ".." ||
            value.Contains('/', StringComparison.Ordinal) ||
            value.Contains('\0', StringComparison.Ordinal)) // служебный символ конца строки (отдельный невидимый символ с кодом 0), запрещен в именах файлов
        {
            throw new InvalidFileNameException($"Недопустимое имя файла: '{value}'.");
        }

        return new FileName(value);
    }

    public override string ToString()
    {
        return Value;
    }
}