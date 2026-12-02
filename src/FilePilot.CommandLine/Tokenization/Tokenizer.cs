using FilePilot.CommandLine.Exceptions;

namespace FilePilot.CommandLine.Tokenization;

public static class Tokenizer
{
    public static IReadOnlyList<Token> Tokenize(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        for (var i = 0; i < input.Length; i++)
        {
            if (char.IsControl(input[i]) && input[i] != '\t')
            {
                throw new TokenizationException(
                    $"Недопустимый управляющий символ в позиции {i}.");
            }
        }

        var tokens = new List<Token>();
        var index = 0;

        while (index < input.Length)
        {
            if (char.IsWhiteSpace(input[index]))
            {
                index++;
                continue;
            }

            var token = input[index] == '"'
                ? ReadQuotedToken(input, ref index)
                : ReadUnquotedToken(input, ref index);

            tokens.Add(token);
        }

        return tokens.AsReadOnly();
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

        // Обратная косая черта — обычный символ. Escape-последовательностей нет.
        while (index < input.Length && input[index] != '"')
        {
            index++;
        }

        if (index == input.Length)
        {
            throw new TokenizationException(
                $"Незакрытая кавычка в позиции {start}.");
        }

        var value = input[(start + 1)..index];
        index++;

        if (index < input.Length && !char.IsWhiteSpace(input[index]))
        {
            throw new TokenizationException(
                $"Ожидается разделитель после кавычек в позиции {index}.");
        }

        return new Token(value, true, start);
    }
}
