using System.Text;
using FilePilot.CommandLine.Exceptions;

namespace FilePilot.CommandLine.Tokenization;

public static class Tokenizer
{
    public static IReadOnlyList<Token> Tokenize(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var tokens = new List<Token>();
        var index = 0;

        while (index < input.Length)
        {
            SkipWhitespace(input, ref index);

            if (index == input.Length)
                break;

            var token = input[index] == '"'
                ? ReadQuotedToken(input, ref index)
                : ReadUnquotedToken(input, ref index);

            tokens.Add(token);
        }

        return tokens.AsReadOnly();
    }

    private static void SkipWhitespace(string input, ref int index)
    {
        while (index < input.Length && char.IsWhiteSpace(input[index]))
        {
            index++;
        }
    }

    private static Token ReadUnquotedToken(string input, ref int index)
    {
        var start = index;

        while (index < input.Length && !char.IsWhiteSpace(input[index]))
        {
            if (input[index] == '"')
            {
                throw new TokenizationException(
                    $"Неожиданная кавычка в позиции {index}.");
            }

            index++;
        }

        return new Token(input[start..index], false, start);
    }

    private static Token ReadQuotedToken(string input, ref int index)
    {
        var start = index;
        index++;

        var value = new StringBuilder();

        while (index < input.Length && input[index] != '"')
        {
            if (input[index] == '\\' && index + 1 < input.Length)
            {
                var escape = input[index + 1];

                switch (escape)
                {
                    case '"' or '\\':
                        value.Append(escape);
                        index += 2;
                        continue;
                    case 'u':
                        AppendUnicodeEscape(input, ref index, value);
                        continue;
                }
            }

            // Неизвестные escape-последовательности сохраняются буквально.
            value.Append(input[index++]);
        }

        if (index == input.Length)
        {
            throw new TokenizationException(
                $"Незакрытая кавычка в позиции {start}.");
        }

        index++;

        if (index < input.Length && !char.IsWhiteSpace(input[index]))
        {
            throw new TokenizationException(
                $"Ожидается разделитель после кавычек в позиции {index}.");
        }

        return new Token(value.ToString(), true, start);
    }

    private static void AppendUnicodeEscape(
        string input,
        ref int index,
        StringBuilder value)
    {
        var decoded = ReadUnicodeEscape(input, index);

        if (char.IsLowSurrogate(decoded))
        {
            throw InvalidUnicodeEscape(index);
        }

        if (char.IsHighSurrogate(decoded))
        {
            if (input.Length - index < 12 ||
                input[index + 6] != '\\' ||
                input[index + 7] != 'u')
            {
                throw InvalidUnicodeEscape(index);
            }

            var low = ReadUnicodeEscape(input, index + 6);

            if (!char.IsLowSurrogate(low))
            {
                throw InvalidUnicodeEscape(index + 6);
            }

            value.Append(decoded).Append(low);
            index += 12;
            return;
        }

        value.Append(decoded);
        index += 6;
    }

    private static char ReadUnicodeEscape(string input, int index)
    {
        if (input.Length - index < 6)
        {
            throw InvalidUnicodeEscape(index);
        }

        var code = 0;

        for (var i = index + 2; i < index + 6; i++)
        {
            var digit = input[i] switch
            {
                >= '0' and <= '9' => input[i] - '0',
                >= 'a' and <= 'f' => input[i] - 'a' + 10,
                >= 'A' and <= 'F' => input[i] - 'A' + 10,
                _ => throw InvalidUnicodeEscape(index)
            };

            code = (code << 4) | digit;
        }

        return (char)code;
    }

    private static TokenizationException InvalidUnicodeEscape(int index)
    {
        return new TokenizationException(
            $"Некорректная последовательность Unicode в позиции {index}: " +
            "ожидается \\uXXXX с корректной суррогатной парой при необходимости.");
    }
}
