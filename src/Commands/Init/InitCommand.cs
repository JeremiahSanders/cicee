using System.CommandLine;

using Cicee.Commands.Init.Repository;
using Cicee.Dependencies;

namespace Cicee.Commands.Init;

public static class InitCommand
{
  private static Option<string?> ImageOption()
  {
    return new Option<string?>(
      name: "--image",
      "-i"
    )
    {
      Description = "Base CI image for $PROJECT_ROOT/ci/Dockerfile.", Required = false
    };
  }

  public static Command Create(ICommandDependencies dependencies)
  {
    Option<string> projectRoot = ProjectRootOption.Create(dependencies);
    Option<string?> image = ImageOption();
    Option<bool> force = ForceOption.Create();
    Command command = new(name: "init", description: "Initialize project. Creates suggested CICEE files.")
    {
      projectRoot, image, force
    };
    command.SetAction(parseResult => InitEntrypoint.HandleAsync(
        dependencies,
        parseResult.GetRequiredValue(projectRoot),
        parseResult.GetValue(image),
        parseResult.GetValue(force)
      )
    );

    command.Add(RepositoryCommand.Create(dependencies));

    return command;
  }
}
