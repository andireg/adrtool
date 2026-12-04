using System.CommandLine;

namespace AdrTool.Cmd.Commands
{
    internal class MainCommand : RootCommand
    {
        public MainCommand()
        {
            Description = "Manages youd architecure decision records";

            Add(new InitCommand());
            Add(new ConfigCommand());
            Add(new AddCommand());
            Add(new ReindexCommand());
            Add(new TemplateCommand());
        }
    }
}