using System.CommandLine;

namespace AdrTool.Cmd.Commands
{
    internal class ListTemplateCommand : CommandBase
    {
        public ListTemplateCommand()
            : base("list", "Lists all templates")
        {
            SetAction(parseResult => Execute(parseResult.GetValue(FolderOption)));
        }

        private void Execute(DirectoryInfo? directory)
            => Process(
                directory,
                static mgr =>
                {
                    foreach (string template in mgr.ListTemplates())
                    {
                        Console.WriteLine(template);
                    }
                });
    }
}