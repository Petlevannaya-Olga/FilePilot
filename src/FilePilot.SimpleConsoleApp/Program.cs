using System.Text;
using FilePilot.SimpleConsoleApp;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = new UTF8Encoding(false);

var showInteractiveUi = !Console.IsInputRedirected && !Console.IsOutputRedirected;

CompositionRoot.Create(
    Console.In,
    Console.Out,
    Console.Error,
    showInteractiveUi,
    useOutputColors: !Console.IsOutputRedirected,
    useErrorColors: !Console.IsErrorRedirected)
    .Run();
