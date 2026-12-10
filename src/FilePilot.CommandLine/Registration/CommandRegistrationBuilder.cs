using FilePilot.CommandLine.Arguments;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

// При добавлении каждого аргумента мы создаём новый объект билдера, тип которого отражает количество и
// типы уже зарегистрированных аргументов.
public sealed class CommandRegistrationBuilder
{
    private readonly CommandDefinition _definition;

    private CommandRegistrationBuilder(CommandDefinition definition)
    {
        _definition = definition;
    }

    public static CommandRegistrationBuilder For(string name)
    {
        return new CommandRegistrationBuilder(new CommandDefinition(name));
    }

    public CommandRegistrationBuilder<string> Required(string name)
        => Required(name, static value => value);

    public CommandRegistrationBuilder<T1> Required<T1>(string name, Func<string, T1> converter)
        => Append(new PositionalArgument<T1>(name, converter));

    public CommandRegistrationBuilder<string> RequiredFlag(string flag, string? name = null)
        => RequiredFlag(flag, static value => value, name);

    public CommandRegistrationBuilder<T1> RequiredFlag<T1>(
        string flag,
        Func<string, T1> converter,
        string? name = null)
        => Append(new FlagArgument<T1>(name ?? flag, flag, converter));

    public CommandRegistrationBuilder<string> OptionalFlag(
        string flag,
        string defaultValue,
        string? name = null)
        => OptionalFlag(flag, static value => value, defaultValue, name);

    public CommandRegistrationBuilder<T1> OptionalFlag<T1>(
        string flag,
        Func<string, T1> converter,
        T1 defaultValue,
        string? name = null)
        => Append(new FlagArgument<T1>(name ?? flag, flag, converter, defaultValue));

    public CommandRegistration Build(Func<IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(creator);

        return _definition.CreateRegistration(_ => creator());
    }

    private CommandRegistrationBuilder<T1> Append<T1>(Argument<T1> argument)
    {
        return new CommandRegistrationBuilder<T1>(
            _definition.Append(argument),
            argument);
    }
}

public sealed class CommandRegistrationBuilder<T1>
{
    private readonly CommandDefinition _definition;
    private readonly Argument<T1> _first;

    internal CommandRegistrationBuilder(
        CommandDefinition definition,
        Argument<T1> first)
    {
        _definition = definition;
        _first = first;
    }

    public CommandRegistrationBuilder<T1, string> Required(string name)
        => Required(name, static value => value);

    public CommandRegistrationBuilder<T1, T2> Required<T2>(string name, Func<string, T2> converter)
        => Append(new PositionalArgument<T2>(name, converter));

    public CommandRegistrationBuilder<T1, string> RequiredFlag(string flag, string? name = null)
        => RequiredFlag(flag, static value => value, name);

    public CommandRegistrationBuilder<T1, T2> RequiredFlag<T2>(
        string flag,
        Func<string, T2> converter,
        string? name = null)
        => Append(new FlagArgument<T2>(name ?? flag, flag, converter));

    public CommandRegistrationBuilder<T1, string> OptionalFlag(
        string flag,
        string defaultValue,
        string? name = null)
        => OptionalFlag(flag, static value => value, defaultValue, name);

    public CommandRegistrationBuilder<T1, T2> OptionalFlag<T2>(
        string flag,
        Func<string, T2> converter,
        T2 defaultValue,
        string? name = null)
        => Append(new FlagArgument<T2>(name ?? flag, flag, converter, defaultValue));

    public CommandRegistration Build(Func<T1, IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(creator);

        return _definition.CreateRegistration(args => creator(args.Get(_first)));
    }

    private CommandRegistrationBuilder<T1, T2> Append<T2>(Argument<T2> argument)
    {
        return new CommandRegistrationBuilder<T1, T2>(
            _definition.Append(argument),
            _first,
            argument);
    }
}

public sealed class CommandRegistrationBuilder<T1, T2>
{
    private readonly CommandDefinition _definition;
    private readonly Argument<T1> _first;
    private readonly Argument<T2> _second;

    internal CommandRegistrationBuilder(
        CommandDefinition definition,
        Argument<T1> first,
        Argument<T2> second)
    {
        _definition = definition;
        _first = first;
        _second = second;
    }

    public CommandRegistrationBuilder<T1, T2, string> Required(string name)
        => Required(name, static value => value);

    public CommandRegistrationBuilder<T1, T2, T3> Required<T3>(string name, Func<string, T3> converter)
        => Append(new PositionalArgument<T3>(name, converter));

    public CommandRegistrationBuilder<T1, T2, string> RequiredFlag(string flag, string? name = null)
        => RequiredFlag(flag, static value => value, name);

    public CommandRegistrationBuilder<T1, T2, T3> RequiredFlag<T3>(
        string flag,
        Func<string, T3> converter,
        string? name = null)
        => Append(new FlagArgument<T3>(name ?? flag, flag, converter));

    public CommandRegistrationBuilder<T1, T2, string> OptionalFlag(
        string flag,
        string defaultValue,
        string? name = null)
        => OptionalFlag(flag, static value => value, defaultValue, name);

    public CommandRegistrationBuilder<T1, T2, T3> OptionalFlag<T3>(
        string flag,
        Func<string, T3> converter,
        T3 defaultValue,
        string? name = null)
        => Append(new FlagArgument<T3>(name ?? flag, flag, converter, defaultValue));

    public CommandRegistration Build(Func<T1, T2, IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(creator);

        return _definition.CreateRegistration(args => creator(
            args.Get(_first),
            args.Get(_second)));
    }

    private CommandRegistrationBuilder<T1, T2, T3> Append<T3>(Argument<T3> argument)
    {
        return new CommandRegistrationBuilder<T1, T2, T3>(
            _definition.Append(argument),
            _first,
            _second,
            argument);
    }
}

public sealed class CommandRegistrationBuilder<T1, T2, T3>
{
    private readonly CommandDefinition _definition;
    private readonly Argument<T1> _first;
    private readonly Argument<T2> _second;
    private readonly Argument<T3> _third;

    internal CommandRegistrationBuilder(
        CommandDefinition definition,
        Argument<T1> first,
        Argument<T2> second,
        Argument<T3> third)
    {
        _definition = definition;
        _first = first;
        _second = second;
        _third = third;
    }

    public CommandRegistration Build(Func<T1, T2, T3, IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(creator);

        return _definition.CreateRegistration(args => creator(
            args.Get(_first),
            args.Get(_second),
            args.Get(_third)));
    }
}
