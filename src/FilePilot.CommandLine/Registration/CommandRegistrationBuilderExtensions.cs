using FilePilot.CommandLine.Definitions.Arguments;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Parsing.Arguments;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public static class CommandRegistrationBuilderExtensions
{
    public static CommandRegistrationBuilder<TNext> Required<TNext>(
        this CommandRegistrationBuilder<ArgumentBinder<string, TNext>> builder,
        string name)
    {
        return builder.Required(name, static value => value);
    }

    public static CommandRegistrationBuilder<TNext> Required<T, TNext>(
        this CommandRegistrationBuilder<ArgumentBinder<T, TNext>> builder,
        string name,
        Func<string, T> converter)
    {
        var argument = new PositionalArgument<T>(name, converter);

        return Bind(builder, argument);
    }

    public static CommandRegistrationBuilder<TNext> RequiredFlag<TNext>(
        this CommandRegistrationBuilder<ArgumentBinder<string, TNext>> builder,
        string flag,
        string? name = null)
    {
        return builder.RequiredFlag(flag, static value => value, name);
    }

    public static CommandRegistrationBuilder<TNext> RequiredFlag<T, TNext>(
        this CommandRegistrationBuilder<ArgumentBinder<T, TNext>> builder,
        string flag,
        Func<string, T> converter,
        string? name = null)
    {
        var argument = new FlagArgument<T>(name ?? flag, flag, converter);

        return Bind(builder, argument);
    }

    public static CommandRegistrationBuilder<TNext> OptionalFlag<TNext>(
        this CommandRegistrationBuilder<ArgumentBinder<string, TNext>> builder,
        string flag,
        string defaultValue,
        string? name = null)
    {
        return builder.OptionalFlag(flag, static value => value, defaultValue, name);
    }

    public static CommandRegistrationBuilder<TNext> OptionalFlag<T, TNext>(
        this CommandRegistrationBuilder<ArgumentBinder<T, TNext>> builder,
        string flag,
        Func<string, T> converter,
        T defaultValue,
        string? name = null)
    {
        var argument = new FlagArgument<T>(name ?? flag, flag, converter, defaultValue);

        return Bind(builder, argument);
    }

    public static CommandRegistration Build(
        this CommandRegistrationBuilder<Func<CommandArguments, IFileSystemCommand>> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        return new CommandRegistration(
            builder.CreateDefinition(),
            builder.Pending);
    }

    private static CommandRegistrationBuilder<TNext> Bind<T, TNext>(
        CommandRegistrationBuilder<ArgumentBinder<T, TNext>> builder,
        Argument<T> argument)
    {
        ArgumentNullException.ThrowIfNull(builder);

        // Связываем источник значения, а не само значение аргумента.
        var next = builder.Pending(args => args.Get(argument));

        return builder.Append(argument, next);
    }
}
