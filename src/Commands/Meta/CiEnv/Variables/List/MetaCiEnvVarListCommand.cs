using System.CommandLine;

using Cicee.Dependencies;

namespace Cicee.Commands.Meta.CiEnv.Variables.List;

public static class MetaCiEnvVarListCommand
{
  public const string CommandName = "list";
  public const string CommandDescription = "Lists the project's CI environment variables.";
  public const string CommandAlias = "ls";

  public static Command Create(ICommandDependencies dependencies)
  {
    Option<string> projectMetadata = ProjectMetadataOption.Create(dependencies);
    Option<string?> name = VariablesOptions.CreateNameOptional(
      description: "Environment variable name 'contains' filter, case insensitive."
    );
    Command command = new(CommandName, CommandDescription)
    {
      projectMetadata, name
    };
    command.Aliases.Add(CommandAlias);

    command.SetAction(parseResult => MetaCiEnvVarListEntrypoint
      .CreateHandler(dependencies)
      .Invoke(
        parseResult.GetRequiredValue(projectMetadata),
        parseResult.GetRequiredValue(name)
      )
    );

    return command;
  }
}
