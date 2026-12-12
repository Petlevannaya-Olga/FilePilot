using System.Text;
using FilePilot.ConsoleApp;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

CompositionRoot
    .Create()
    .Run();
