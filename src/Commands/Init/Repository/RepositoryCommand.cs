using System.CommandLine;

using Cicee.Commands.Lib;
using Cicee.Commands.Template.Lib;
using Cicee.Dependencies;

namespace Cicee.Commands.Init.Repository;

public static class RepositoryCommand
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

  private static Option<bool> InitCiLibOption()
  {
    return new Option<bool>(
      name: "--ci-lib",
      "-l"
    )
    {
      DefaultValueFactory = argumentResult => false, Description = TemplateLibCommand.Description, Required = false
    };
  }

  public static Command Create(ICommandDependencies dependencies)
  {
    Option<string> projectRoot = ProjectRootOption.Create(dependencies);
    Option<string?> image = ImageOption();
    Option<bool> force = ForceOption.Create();
    Option<bool> initCiLib = InitCiLibOption();
    Option<LibraryShellTemplate?> shell = ShellOption.CreateOptional();
    Command command = new(
      name: "repository",
      description:
      "Initialize project repository. Creates suggested CICEE files and continuous integration scripts. Optionally includes CICEE CI library."
    )
    {
      projectRoot,
      image,
      force,
      initCiLib,
      shell
    };
    command.SetAction(parseResult => RepositoryEntrypoint.HandleAsync(
        dependencies,
        parseResult.GetRequiredValue(projectRoot),
        parseResult.GetValue(image),
        parseResult.GetValue(force),
        parseResult.GetValue(initCiLib),
        parseResult.GetValue(shell)
      )
    );

    return command;
  }
}
