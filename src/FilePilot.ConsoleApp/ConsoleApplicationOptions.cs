namespace FilePilot.ConsoleApp;

public readonly struct ConsoleApplicationOptions
{
    public bool ShowInteractiveUi { get; init; }

    public bool UseOutputColors { get; init; }

    public bool UseErrorColors { get; init; }
}
