namespace FilePilot.CommandLine.Pipelines;

internal static class Pipeline<TInput>
{
    public static Pipeline<TInput, TOutput> From<TOutput>(
        Func<TInput, TOutput> step)
    {
        return new Pipeline<TInput, TOutput>(step);
    }
}

internal sealed class Pipeline<TInput, TOutput>
{
    private readonly Func<TInput, TOutput> _execute;

    internal Pipeline(Func<TInput, TOutput> execute)
    {
        ArgumentNullException.ThrowIfNull(execute);
        _execute = execute;
    }

    public Pipeline<TInput, TNext> Then<TNext>(
        Func<TOutput, TNext> step)
    {
        ArgumentNullException.ThrowIfNull(step);

        var previous = _execute;

        return new Pipeline<TInput, TNext>(input => step(previous(input)));
    }

    public TOutput Execute(TInput input)
    {
        return _execute(input);
    }
}
