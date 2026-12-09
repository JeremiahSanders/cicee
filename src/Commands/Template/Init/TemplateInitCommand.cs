using System.CommandLine;

using Cicee.Dependencies;

namespace Cicee.Commands.Template.Init;

public static class TemplateInitCommand
{
  public static Command Create(ICommandDependencies dependencies)
  {
    Option<string> projectRoot = ProjectRootOption.Create(dependencies);
    Option<bool> force = ForceOption.Create();
    Command command = new(name: "init", description: "Initialize project CI scripts.")
    {
      projectRoot, force
    };
    command.SetAction(parseResult => TemplateInitEntrypoint.HandleAsync(
        dependencies,
        parseResult.GetRequiredValue(projectRoot),
        parseResult.GetValue(force)
      )
    );

    return command;
  }
}
