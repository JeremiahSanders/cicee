using System.CommandLine;

using Cicee.Commands.Meta.CiEnv;
using Cicee.Commands.Meta.Version;
using Cicee.Dependencies;

namespace Cicee.Commands.Meta;

public static class MetaCommand
{
  public static Command Create(ICommandDependencies dependencies)
  {
    Command command = new(name: "meta", description: "Commands interacting with project metadata.");

    command.Add(CiEnvironmentCommand.Create(dependencies));
    command.Add(MetaVersionCommand.Create(dependencies));

    return command;
  }
}
