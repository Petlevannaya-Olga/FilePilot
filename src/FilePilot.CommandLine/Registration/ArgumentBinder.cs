using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Parsing.Arguments;

namespace FilePilot.CommandLine.Registration;

public delegate TNext ArgumentBinder<in T, out TNext>(Func<ParsedArguments, T> read);
