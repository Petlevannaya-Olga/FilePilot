using FilePilot.CommandLine.Parsing;

namespace FilePilot.CommandLine.Registration;

public delegate TNext ArgumentBinder<T, TNext>(
    Func<ParsedArguments, T> read);
