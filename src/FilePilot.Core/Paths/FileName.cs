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
            string.Equals(value, ".", StringComparison.Ordinal) ||
            string.Equals(value, "..", StringComparison.Ordinal) ||
            value.Contains('/', StringComparison.Ordinal) ||
            value.Contains('\0', StringComparison.Ordinal)) // NUL запрещён в именах файлов.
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
