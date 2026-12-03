namespace FilePilot.CommandLine.Parsing;

internal sealed class Pipeline<TInput, TOutput>
{
    private readonly Func<TInput, TOutput> _execute;

    public Pipeline(Func<TInput, TOutput> execute)
    {
        ArgumentNullException.ThrowIfNull(execute);
        _execute = execute;
    }

    public Pipeline<TInput, TNext> Then<TNext>(
        Func<TOutput, TNext> next)
    {
        ArgumentNullException.ThrowIfNull(next);

        var previous = _execute;

        return new Pipeline<TInput, TNext>(
            input => next(previous(input)));
    }

    public TOutput Execute(TInput input)
    {
        return _execute(input);
    }
}
