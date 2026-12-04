using System.CommandLine;

namespace AdrTool.Cmd.Commands
{
    internal class TemplateCommand : Command
    {
        public TemplateCommand()
            : base("template", "Manages templates")
        {
            Add(new ListTemplateCommand());
            Add(new DefaultTemplateCommand());
            Add(new AddTemplateCommand());
            Add(new RemoveTemplateCommand());
        }
    }
}