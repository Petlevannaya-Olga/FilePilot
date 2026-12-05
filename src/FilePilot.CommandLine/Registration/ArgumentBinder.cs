using FilePilot.CommandLine.Arguments;

namespace FilePilot.CommandLine.Registration;

public delegate TNext ArgumentBinder<in T, out TNext>(Func<CommandArguments, T> read);
