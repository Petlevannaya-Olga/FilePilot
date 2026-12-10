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
        if (value is null or "" ||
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

    // Сегменты уже проверены и нормализованы резолвером.
    internal static AbsoluteVirtualPath FromNormalizedSegments(List<string> segments)
    {
        return segments.Count == 0
            ? Root
            : new AbsoluteVirtualPath("/" + string.Join('/', segments));
    }

    private static bool HasNormalizedSegments(string value)
    {
        // Корневой путь "/" уже является нормализованным.
        if (string.Equals(value, "/", StringComparison.Ordinal))
            return true;

        // Пропускаем начальный символ '/'.
        // AsSpan позволяет работать с частью строки без создания новой строки.
        var path = value.AsSpan(1);

        // Разбиваем путь на сегменты по символу '/'.
        // Split возвращает диапазоны (Range), определяющие границы сегментов.
        foreach (var range in path.Split('/'))
        {
            // Получаем очередной сегмент пути без создания новой строки.
            var segment = path[range];

            // В нормализованном пути не допускаются:
            // ""   — пустой сегмент (двойной или завершающий '/');
            // "."  — ссылка на текущий каталог;
            // ".." — ссылка на родительский каталог.
            if (segment is "" or "." or "..")
            {
                return false;
            }
        }

        // Все сегменты прошли проверку.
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
