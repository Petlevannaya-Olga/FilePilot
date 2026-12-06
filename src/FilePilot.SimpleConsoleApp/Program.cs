using System.Text;
using FilePilot.SimpleConsoleApp;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = new UTF8Encoding(false);

var options = new ConsoleApplicationOptions
{
    ShowInteractiveUi = !Console.IsInputRedirected && !Console.IsOutputRedirected,
    UseOutputColors = !Console.IsOutputRedirected,
    UseErrorColors = !Console.IsErrorRedirected,
};

CompositionRoot
    .Create(Console.In, Console.Out, Console.Error, options)
    .Run();
