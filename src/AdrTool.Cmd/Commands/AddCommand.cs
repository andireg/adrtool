using System.CommandLine;

namespace AdrTool.Cmd.Commands
{
    internal class AddCommand : CommandBase
    {
        private readonly Argument<string> titleArgument = new("title")
        {
            Description = "Title of the record",
        };
        private readonly Option<string?> templateOption = new("--template")
        {
            Description = "Template to use. If not given, the default template is used.",
        };

        public AddCommand()
            : base("add", "Adds a new record")
        {
            Add(templateOption);
            Add(titleArgument);
            SetAction(parseResult => Execute(
                parseResult.GetRequiredValue(titleArgument),
                parseResult.GetValue(FolderOption),
                parseResult.GetValue(templateOption)));
        }

        private void Execute(string title, DirectoryInfo? directory, string? template)
            => Process(
                directory, 
                static (mgr, param) => mgr.AddRecordAsync(param.title, param.template).GetAwaiter().GetResult(), 
                new { title, template });
    }
}