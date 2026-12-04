using System.CommandLine;

namespace AdrTool.Cmd.Commands;

internal class ConfigCommand : CommandBase
{
    private readonly Argument<string> keyArgument = new("key")
    {
        Description = "Key of the config",
    };
    private readonly Argument<string?> valueArgument = new("value")
    {
        Description = "Value of the config",
        Arity = ArgumentArity.ZeroOrOne,
    };

    public ConfigCommand()
        : base("config", "Set a config")
    {
        Add(keyArgument);
        Add(valueArgument);
        SetAction(parseResult => Execute(
            parseResult.GetRequiredValue(keyArgument),
            parseResult.GetValue(valueArgument),
            parseResult.GetValue(FolderOption)));
    }

    private void Execute(string key, string? value, DirectoryInfo? directory)
        => Process(
            directory,
            static (mgr, param) => mgr.SetConfigAsync(param.key, param.value).GetAwaiter().GetResult(),
            new { key, value });
}