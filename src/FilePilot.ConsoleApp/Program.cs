using System.Text;
using FilePilot.ConsoleApp;
using Spectre.Console;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = new UTF8Encoding(false);

var output = CreateConsole(Console.Out, Console.IsOutputRedirected);
var error = CreateConsole(Console.Error, Console.IsErrorRedirected);

var showInteractiveUi = !Console.IsInputRedirected && !Console.IsOutputRedirected;

CompositionRoot
    .Create(Console.In, output, error, showInteractiveUi)
    .Run();
return;

static IAnsiConsole CreateConsole(TextWriter writer, bool redirected)
{
    return AnsiConsole.Create(new AnsiConsoleSettings
    {
        Out = new AnsiConsoleOutput(writer),
        Ansi = redirected ? AnsiSupport.No : AnsiSupport.Detect,
    });
}
