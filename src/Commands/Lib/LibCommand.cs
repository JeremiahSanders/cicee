using System.CommandLine;

using Cicee.Commands.Lib.Exec;
using Cicee.Dependencies;

namespace Cicee.Commands.Lib;

public static class LibCommand
{
  public static Command Create(ICommandDependencies dependencies)
  {
    Option<LibraryShellTemplate?> shellOption = ShellOption.CreateOptional();
    Command command = new(
      name: "lib",
      description:
      "Gets the path of the CICEE shell script library. Intended to be used as the target of 'source', i.e., 'source \"$(cicee lib --shell bash)\"'."
    )
    {
      shellOption
    };
    command.SetAction(parseResult => LibEntrypoint
      .CreateHandler(dependencies)
      .Invoke(parseResult.GetValue(shellOption))
    );

    command.Add(LibExecCommand.Create(dependencies));

    return command;
  }
}
