using System.CommandLine;

using Cicee.Commands.Meta.CiEnv.Variables;
using Cicee.Dependencies;

namespace Cicee.Commands.Meta.CiEnv;

public static class CiEnvironmentCommand
{
  public const string CommandName = "cienvironment";
  public const string CommandDescription = "Commands related to the project's CI environment.";
  public const string CommandAlias = "cienv";

  public static Command Create(ICommandDependencies dependencies)
  {
    Command command = new(CommandName, CommandDescription)
    {
      Aliases =
      {
        CommandAlias
      }
    };

    command.Add(VariablesCommand.Create(dependencies));

    return command;
  }
}
