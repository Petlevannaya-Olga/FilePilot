using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Paths;

public sealed record VirtualPath
{
    public string Value { get; }

    public bool IsAbsolute => Value[0] == '/';

    private VirtualPath(string value)
    {
        Value = value;
    }

    public static VirtualPath Parse(string? value)
    {
        if (string.IsNullOrEmpty(value) || value.Contains('\0', StringComparison.Ordinal))
        {
            throw new InvalidVirtualPathException($"Недопустимый виртуальный путь: '{value}'.");
        }

        return new VirtualPath(value);
    }

    public override string ToString()
    {
        return Value;
    }
}
