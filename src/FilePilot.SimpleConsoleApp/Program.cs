using System.Text;
using FilePilot.CommandLine.Parsing;
using FilePilot.CommandLine.Registration;
using FilePilot.Core.Connections;
using FilePilot.Core.Exceptions;
using FilePilot.Core.Policies.Connections;
using FilePilot.Infrastructure.FileSystems.Local;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var fileSystems = new FileSystemFactoryRegistry()
    .Register("local", LocalFileSystemBuilder
        .Default()
        .AddAddressPolicy(new NoWhitespaceConnectionAddressPolicy())
        .AddAddressPolicy(new ForbiddenCharactersConnectionAddressPolicy('<', '>', '"', '|', '?', '*'))
        .Build());

var commands = new CommandRegistry().RegisterStandard(fileSystems);

var parser = CommandParser.From(commands);

using var session = new FileSystemSession();

while (true)
{
    Console.Write(session.IsConnected ? "/> " : "disconnected> ");

    var line = Console.ReadLine();

    if (line is null || string.Equals(line.Trim(), "exit", StringComparison.Ordinal))
        break;

    if (string.IsNullOrWhiteSpace(line))
        continue;

    try
    {
        var command = parser.Parse(line);
        command.Execute(session);
    }
    catch (FilePilotException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}