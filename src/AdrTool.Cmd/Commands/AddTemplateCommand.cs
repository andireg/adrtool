using System.CommandLine;

namespace AdrTool.Cmd.Commands
{
    internal class AddTemplateCommand : CommandBase
    {
        private readonly Argument<string> nameArgument = new("name")
        {
            Description = "Name of the template",
        };

        public AddTemplateCommand()
            : base("add", "Adds a template")
        {
            Add(nameArgument);
            SetAction(parseResult => Execute(
                parseResult.GetRequiredValue(nameArgument),
                parseResult.GetValue(FolderOption)));
        }

        private void Execute(string name, DirectoryInfo? directory)
            => Process(directory, static (mgr, nameParam) => mgr.AddTemplate(nameParam), name);
    }
}