using System.Text;
using FilePilot.ConsoleApp;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = new UTF8Encoding(false);

CompositionRoot
    .Create()
    .Run();
