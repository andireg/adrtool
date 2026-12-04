using System.CommandLine;
using AdrTool.Cmd.Commands;

return await new MainCommand()
    .Parse(Environment.GetCommandLineArgs().Skip(1).ToArray())
    .InvokeAsync();