using FilePilot.CommandLine.Arguments;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public static class CommandRegistrationBuilderExtensions
{
    public static CommandRegistrationBuilder<ArgumentBinder<string, TPending>> Required<TPending>(
        this CommandRegistrationBuilder<TPending> builder,
        string name)
    {
        return builder.Required(name, static value => value);
    }

    public static CommandRegistrationBuilder<ArgumentBinder<T, TPending>> Required<T, TPending>(
        this CommandRegistrationBuilder<TPending> builder,
        string name,
        Func<string, T> converter)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.Append(new PositionalArgument<T>(name, converter));
    }

    public static CommandRegistrationBuilder<ArgumentBinder<string, TPending>> RequiredFlag<TPending>(
        this CommandRegistrationBuilder<TPending> builder,
        string flag,
        string? name = null)
    {
        return builder.RequiredFlag(flag, static value => value, name);
    }

    public static CommandRegistrationBuilder<ArgumentBinder<T, TPending>> RequiredFlag<T, TPending>(
        this CommandRegistrationBuilder<TPending> builder,
        string flag,
        Func<string, T> converter,
        string? name = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.Append(new FlagArgument<T>(name ?? flag, flag, converter));
    }

    public static CommandRegistrationBuilder<ArgumentBinder<string, TPending>> OptionalFlag<TPending>(
        this CommandRegistrationBuilder<TPending> builder,
        string flag,
        string defaultValue,
        string? name = null)
    {
        return builder.OptionalFlag(flag, static value => value, defaultValue, name);
    }

    public static CommandRegistrationBuilder<ArgumentBinder<T, TPending>> OptionalFlag<T, TPending>(
        this CommandRegistrationBuilder<TPending> builder,
        string flag,
        Func<string, T> converter,
        T defaultValue,
        string? name = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.Append(new FlagArgument<T>(name ?? flag, flag, converter, defaultValue));
    }

    public static CommandRegistration Build(
        this CommandRegistrationBuilder<Func<CommandArguments, IFileSystemCommand>> builder,
        Func<IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(creator);

        return builder.CreateRegistration(_ => creator());
    }

    public static CommandRegistration Build<T>(
        this CommandRegistrationBuilder<ArgumentBinder<T, Func<CommandArguments, IFileSystemCommand>>> builder,
        Func<T, IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(creator);

        return builder.CreateRegistration(
            read =>
                args => creator(read(args)));
    }

    public static CommandRegistration Build<T1, T2>(
        this CommandRegistrationBuilder<ArgumentBinder<T2, ArgumentBinder<T1,
            Func<CommandArguments, IFileSystemCommand>>>> builder,
        Func<T1, T2, IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(creator);

        return builder.CreateRegistration(
            readSecond =>
                readFirst =>
                    args => creator(
                        readFirst(args),
                        readSecond(args)));

/*
        return builder.CreateRegistration(readSecond =>
        {
            return readFirst =>
            {
                return args =>
                {
                    var first = readFirst(args);
                    var second = readSecond(args);

                    return creator(first, second);
                };
            };
        });
*/
    }

    public static CommandRegistration Build<T1, T2, T3>(
        this CommandRegistrationBuilder<ArgumentBinder<T3, ArgumentBinder<T2, ArgumentBinder<T1,
            Func<CommandArguments, IFileSystemCommand>>>>> builder,
        Func<T1, T2, T3, IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(creator);

        return builder.CreateRegistration(
            readThird =>
                readSecond =>
                    readFirst =>
                        args => creator(
                            readFirst(args),
                            readSecond(args),
                            readThird(args)));
    }
}