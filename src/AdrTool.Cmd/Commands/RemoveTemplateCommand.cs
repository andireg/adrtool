using System.CommandLine;

namespace AdrTool.Cmd.Commands
{
    internal class RemoveTemplateCommand : CommandBase
    {
        private readonly Argument<string> nameArgument = new("name")
        {
            Description = "Name of the template",
        };

        public RemoveTemplateCommand()
            : base("remove", "Removes a template")
        {
            Add(nameArgument);
            SetAction(parseResult => Execute(
                parseResult.GetRequiredValue(nameArgument),
                parseResult.GetValue(FolderOption)));
        }

        private void Execute(string name, DirectoryInfo? directory)
            => Process(directory, static (mgr, nameParam) => mgr.RemoveTemplate(nameParam), name);
    }
}