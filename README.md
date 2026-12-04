# AdrTool

AdrTool is a cross-platform .NET command-line tool for creating and maintaining Architecture Decision Records (ADRs).

## Features

- Initializes a structured ADR workspace.
- Creates numbered ADR files from a template.
- Supports nested ADR folders.
- Generates and updates index files.
- Supports custom and default templates.
- Stores project settings in `settings.json`.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later.

## Installation

Install AdrTool as a global .NET tool:

```shell
dotnet tool install --global AdrTool.Cmd
```

After installation, the `adr` command is available:

```shell
adr --help
```

Update an existing installation with:

```shell
dotnet tool update --global AdrTool.Cmd
```

## Quick start

Initialize an ADR workspace in the current directory:

```shell
adr init
```

This creates:

```text
docs/
templates/
settings.json
```

Add a record:

```shell
adr add "Use PostgreSQL"
```

This creates a numbered Markdown file in `docs/` and updates the index.

Use a specific template:

```shell
adr add "Use PostgreSQL" --template architecture
```

By default, AdrTool uses the `default` template.

## Commands

Every command accepts `--folder <path>` to target a directory other than the current working directory.

### Initialize

```shell
adr init [--folder <path>]
```

Creates the ADR folder structure and the default template.

### Add a record

```shell
adr add "<title>" [--template <name>] [--folder <path>]
```

Titles containing `/` or `\` are placed in the corresponding subfolder.

### Reindex

```shell
adr reindex [--folder <path>]
```

Regenerates ADR index files and normalizes record filenames.

### Configure the workspace

```shell
adr config <key> <value> [--folder <path>]
```

Available settings:

| Key | Type | Default | Description |
| --- | --- | --- | --- |
| `Scope` | string | empty | Prefix added to record names and index entries. |
| `UniqueNumbers` | boolean | `false` | Uses one global number sequence across all subfolders instead of a local sequence per folder. |

Examples:

```shell
adr config Scope ADR
adr config UniqueNumbers true
```

For a boolean setting, omitting the value disables it:

```shell
adr config UniqueNumbers
```

### Manage templates

List templates:

```shell
adr template list [--folder <path>]
```

Set the default template:

```shell
adr template default <name> [--folder <path>]
```

Create a new template by copying the current default:

```shell
adr template add <name> [--folder <path>]
```

Remove a template:

```shell
adr template remove <name> [--folder <path>]
```

Templates are Markdown files in `templates/`. The generated template supports placeholders such as `{%title}` and `{%date:yyyy-MM-dd}`.

## Development

The solution uses:

- .NET 10
- The modern `.slnx` solution format
- Central Package Management
- xUnit v3

Restore and build:

```shell
dotnet restore
dotnet build
```

Run the tests:

```shell
dotnet test
```

## Project structure

```text
src/
  AdrTool.Cmd/       Command-line application
  AdrTool.Core/      ADR and template logic
tests/
  AdrTool.Tests/     xUnit test project
```

## License

See [LICENSE](LICENSE).
