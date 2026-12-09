using System;
using System.CommandLine;

using Cicee.Dependencies;

namespace Cicee.Commands.Env.Require;

public static class EnvRequireCommand
{
  public static Command Create(ICommandDependencies dependencies)
  {
    Option<string?> projectRoot = ProjectRootOption.CreateOptional(dependencies);
    Option<string?> file = ProjectMetadataFile(() =>
      {
        LanguageExt.Option<string> possibleValue = ProjectMetadataOption.GetDefaultMetadataPathProvider(dependencies);

        return possibleValue.IsSome ? possibleValue.IfNone(string.Empty) : null;
      }
    );
    Command command = new(name: "require", description: "Require that the environment contains all required variables.")
    {
      projectRoot, file
    };
    command.SetAction(parseResult => EnvRequireEntrypoint.HandleAsync(
        dependencies,
        parseResult.GetValue(projectRoot),
        parseResult.GetValue(file)
      )
    );

    return command;
  }

  private static Option<string?> ProjectMetadataFile(Func<string?> getDefaultValue)
  {
    return new Option<string?>(
      name: "--metadata",
      "-m",
      "--file",
      "-f"
    )
    {
      Description = "Project metadata file.",
      Required = false,
      DefaultValueFactory = argumentResult => getDefaultValue()
    };
  }
}
