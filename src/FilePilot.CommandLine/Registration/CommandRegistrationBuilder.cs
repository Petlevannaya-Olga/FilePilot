using FilePilot.CommandLine.Arguments;
using FilePilot.Core.Commands;

namespace FilePilot.CommandLine.Registration;

public sealed class CommandRegistrationBuilder
{
    private readonly string _name;

    internal CommandRegistrationBuilder(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _name = name;
    }

    public CommandRegistration Build(Func<IFileSystemCommand> creator)
    {
        ArgumentNullException.ThrowIfNull(creator);
        return CommandRegistration.Prepare(_name, [], _ => creator());
    }

    public CommandRegistrationBuilder<Func<T, IFileSystemCommand>> WithArguments<T>(Argument<T> argument)
    {
        ArgumentNullException.ThrowIfNull(argument);
        return CreateBuilder<Func<T, IFileSystemCommand>>(
            [argument], (creator, values) => creator(argument.Read(values[0])));
    }

    public CommandRegistrationBuilder<Func<T1, T2, IFileSystemCommand>> WithArguments<T1, T2>(
        Argument<T1> first, Argument<T2> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return CreateBuilder<Func<T1, T2, IFileSystemCommand>>(
            [first, second], (creator, values) => creator(first.Read(values[0]), second.Read(values[1])));
    }

    public CommandRegistrationBuilder<Func<T1, T2, T3, IFileSystemCommand>> WithArguments<T1, T2, T3>(
        Argument<T1> first, Argument<T2> second, Argument<T3> third)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(third);
        return CreateBuilder<Func<T1, T2, T3, IFileSystemCommand>>(
            [first, second, third], (creator, values) => creator(
                first.Read(values[0]), second.Read(values[1]), third.Read(values[2])));
    }

    private CommandRegistrationBuilder<TCreator> CreateBuilder<TCreator>(
        Argument[] arguments, Func<TCreator, string?[], IFileSystemCommand> invoke)
        where TCreator : Delegate
    {
        var name = _name;
        return new CommandRegistrationBuilder<TCreator>(
            creator => CommandRegistration.Prepare(name, arguments, values => invoke(creator, values)));
    }
}

public sealed class CommandRegistrationBuilder<TCreator> where TCreator : Delegate
{
    private readonly Func<TCreator, CommandRegistration> _build;

    internal CommandRegistrationBuilder(Func<TCreator, CommandRegistration> build)
    {
        _build = build;
    }

    public CommandRegistration Build(TCreator creator)
    {
        ArgumentNullException.ThrowIfNull(creator);
        return _build(creator);
    }
}
