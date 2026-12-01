namespace FilePilot.CommandLine.Tokenization;

public readonly record struct Token(
    string Value,
    bool IsQuoted,
    int Position);
