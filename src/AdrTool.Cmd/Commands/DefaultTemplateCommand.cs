using System.CommandLine;

namespace AdrTool.Cmd.Commands
{
    internal class DefaultTemplateCommand : CommandBase
    {
        private readonly Argument<string> nameArgument = new("name")
        {
            Description = "Name of the template",
        };

        public DefaultTemplateCommand()
            : base("default", "Sets a new default template")
        {
            Add(nameArgument);
            SetAction(parseResult => Execute(
                parseResult.GetRequiredValue(nameArgument),
                parseResult.GetValue(FolderOption)));
        }

        private void Execute(string name, DirectoryInfo? directory)
            => Process(directory, static (mgr, nameParam) => mgr.SetDefaultTemplate(nameParam), name);
    }
}