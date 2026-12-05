using System.CommandLine;

using Cicee.Dependencies;

namespace Cicee.Commands.Exec;

public static class ExecCommand
{
  private static Option<string> ServiceCommandOption()
  {
    return new Option<string>(
      name: "--command",
      "-c"
    )
    {
      Description = "Execution command", Required = false
    };
  }

  private static Option<string?> ServiceEntrypointOption()
  {
    return new Option<string?>(
      name: "--entrypoint",
      "-e"
    )
    {
      Description = "Execution entrypoint", Required = false
    };
  }

  private static Option<string?> ImageOption()
  {
    return new Option<string?>(
      name: "--image",
      "-i"
    )
    {
      Description = "Execution image. Overrides $PROJECT_ROOT/ci/Dockerfile.", Required = false
    };
  }

  private static Option<ExecInvocationHarness> InvocationHarnessOption()
  {
    return new Option<ExecInvocationHarness>(
      name: "--harness",
      "-h"
    )
    {
      DefaultValueFactory = argumentResult => ExecInvocationHarness.Direct,
      Description =
        "Invocation harness. Determines if CICEE directly invokes Docker commands or uses a shell script to invoke Docker commands.",
      Required = false
    };
  }

  private static Option<ExecVerbosity> VerbosityOption()
  {
    return new Option<ExecVerbosity>(
      name: "--verbosity",
      "-v"
    )
    {
      DefaultValueFactory = argumentResult => ExecVerbosity.Normal,
      Description = "Execution progress verbosity. Only applicable when using 'Direct' harness.",
      Required = false
    };
  }

  public static Command Create(ICommandDependencies dependencies)
  {
    Option<string> projectRoot = ProjectRootOption.Create(dependencies);
    Option<string> serviceCommand = ServiceCommandOption();
    Option<string?> serviceEntrypoint = ServiceEntrypointOption();
    Option<string?> image = ImageOption();
    Option<ExecInvocationHarness> harness = InvocationHarnessOption();
    Option<ExecVerbosity> verbosity = VerbosityOption();
    Command command = new(name: "exec", description: "Execute a command in a containerized execution environment.")
    {
      projectRoot,
      serviceCommand,
      serviceEntrypoint,
      image,
      harness,
      verbosity
    };
    command.SetAction(parseResult =>
      ExecEntrypoint.HandleAsync(
        dependencies,
        parseResult.GetRequiredValue(projectRoot),
        parseResult.GetValue(serviceCommand),
        parseResult.GetValue(serviceEntrypoint),
        parseResult.GetValue(image),
        parseResult.GetValue(harness),
        parseResult.GetValue(verbosity)
      )
    );

    return command;
  }
}
