using System.Diagnostics.CodeAnalysis;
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

        if (!HasNormalizedSegments(value))
        {
            throw new InvalidVirtualPathException($"Ожидается нормализованный абсолютный путь: '{value}'.");
        }

        return value.Length == 1 ? Root : new AbsoluteVirtualPath(value);
    }

    // Виртуальный путь уже проверен на пустоту и NUL при создании VirtualPath.
    internal static bool TryFromNormalized(
        VirtualPath path,
        [NotNullWhen(true)] out AbsoluteVirtualPath? result)
    {
        if (!path.IsAbsolute || !HasNormalizedSegments(path.Value))
        {
            result = null;
            return false;
        }

        result = path.Value.Length == 1 ? Root : new AbsoluteVirtualPath(path.Value);
        return true;
    }

    private static bool HasNormalizedSegments(string value)
    {
        if (value.Length == 1)
            return true;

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
                return false;
            }

            if (separatorIndex < 0)
            {
                break;
            }

            remaining = remaining[(separatorIndex + 1)..];
        }

        return true;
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
