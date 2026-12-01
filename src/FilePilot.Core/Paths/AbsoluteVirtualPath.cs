using FilePilot.Core.Exceptions;

namespace FilePilot.Core.Paths;

public sealed record AbsoluteVirtualPath
{
    public static AbsoluteVirtualPath Root { get; } = new("/");

    public string Value { get; }

    public bool IsRoot => Value.Length == 1;

    public FileName? Name => IsRoot
        ? null
        : FileName.Parse(Value[(Value.LastIndexOf('/') + 1)..]);

    private AbsoluteVirtualPath(string value)
    {
        Value = value;
    }

    public static AbsoluteVirtualPath Parse(string? value)
    {
        if (string.IsNullOrEmpty(value) ||
            value[0] != '/' ||
            value.Contains('\0', StringComparison.Ordinal))
        {
            throw new InvalidVirtualPathException($"Ожидается абсолютный виртуальный путь: '{value}'.");
        }

        if (value.Length == 1)
        {
            return Root;
        }

        var remaining = value.AsSpan(1);

        while (true)
        {
            var separatorIndex = remaining.IndexOf('/');
            var segment = separatorIndex < 0
                ? remaining
                : remaining[..separatorIndex];

            if (segment.IsEmpty ||
                segment.SequenceEqual(".".AsSpan()) ||
                segment.SequenceEqual("..".AsSpan()))
            {
                throw new InvalidVirtualPathException($"Ожидается нормализованный абсолютный путь: '{value}'.");
            }

            if (separatorIndex < 0)
            {
                break;
            }

            remaining = remaining[(separatorIndex + 1)..];
        }

        return new AbsoluteVirtualPath(value);
    }

    public AbsoluteVirtualPath GetParent()
    {
        if (IsRoot)
        {
            throw new PathOutsideRootException("У корня подключения нет родительского каталога.");
        }

        var separatorIndex = Value.LastIndexOf('/');

        return separatorIndex == 0
            ? Root
            : new AbsoluteVirtualPath(Value[..separatorIndex]);
    }

    public AbsoluteVirtualPath Append(FileName name)
    {
        ArgumentNullException.ThrowIfNull(name);

        var value = IsRoot
            ? "/" + name.Value
            : Value + "/" + name.Value;

        return new AbsoluteVirtualPath(value);
    }

    public override string ToString()
    {
        return Value;
    }
}