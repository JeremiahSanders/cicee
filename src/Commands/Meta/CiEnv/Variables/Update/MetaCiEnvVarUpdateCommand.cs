using System.CommandLine;

using Cicee.Dependencies;

namespace Cicee.Commands.Meta.CiEnv.Variables.Update;

public static class MetaCiEnvVarUpdateCommand
{
  public const string CommandName = "update";
  public const string CommandDescription = "Modifies an existing project CI environment variable.";

  public static Command Create(ICommandDependencies dependencies)
  {
    Option<string> projectMetadata = ProjectMetadataOption.Create(dependencies);
    Option<string> name = VariablesOptions.CreateNameRequired();
    Option<string?> description = CreateDescriptionOption();
    Option<bool?> required = CreateRequiredOption();
    Option<bool?> secret = CreateSecretOption();
    Option<string?> defaultValue = VariablesOptions.CreateDefaultValueOption();
    Command command = new(CommandName, CommandDescription)
    {
      projectMetadata,
      name,
      description,
      required,
      secret,
      defaultValue
    };
    command.SetAction(parseResult =>
      MetaCiEnvVarUpdateEntrypoint
        .CreateHandler(dependencies)
        .Invoke(
          parseResult.GetRequiredValue(projectMetadata),
          parseResult.GetRequiredValue(name),
          parseResult.GetValue(description),
          parseResult.GetValue(required),
          parseResult.GetValue(secret),
          parseResult.GetValue(defaultValue)
        )
    );

    return command;
  }

  private static Option<bool?> CreateSecretOption()
  {
    const string optionName = "--secret";
    const string optionShort = "-s";
    const string optionDescription = "Is this environment variable secret?";

    return new Option<bool?>(
      optionName,
      optionShort
    )
    {
      DefaultValueFactory = argumentResult => null, Description = optionDescription
    };
  }

  private static Option<bool?> CreateRequiredOption()
  {
    const string optionName = "--required";
    const string optionShort = "-r";
    const string optionDescription = "Is this environment variable required?";

    return new Option<bool?>(
      optionName,
      optionShort
    )
    {
      DefaultValueFactory = argumentResult => null, Description = optionDescription
    };
  }

  private static Option<string?> CreateDescriptionOption()
  {
    const string optionName = "--description";
    const string optionShort = "-d";
    const string optionDescription = "Environment variable description.";

    return new Option<string?>(
      optionName,
      optionShort
    )
    {
      DefaultValueFactory = argumentResult => null, Description = optionDescription
    };
  }
}
