using System.CommandLine;

namespace AdrTool.Cmd.Commands
{
    internal class ReindexCommand : CommandBase
    {
        public ReindexCommand()
            : base("reindex", "Performs a re-index")
        {
            SetAction(parseResult => Execute(parseResult.GetValue(FolderOption)));
        }

        private void Execute(DirectoryInfo? directory)
            => Process(directory, static mgr => mgr.ReindexAsync().GetAwaiter().GetResult());
    }
}