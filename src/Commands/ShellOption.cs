using System.CommandLine;

using Cicee.Commands.Lib;

namespace Cicee.Commands;

public static class ShellOption
{
  private const string commandName = "--shell";
  private const string shortAlias = "-s";

  public static Option<LibraryShellTemplate?> CreateOptional()
  {
    Option<LibraryShellTemplate?> option = new(
      commandName,
      shortAlias
    )
    {
      DefaultValueFactory = argumentResult => LibraryShellTemplate.Bash,
      Description = "Shell template.",
      Required = false
    };

    return option;
  }

  public static Option<LibraryShellTemplate> CreateRequired()
  {
    Option<LibraryShellTemplate> option = new(commandName, shortAlias)
    {
      DefaultValueFactory = argumentResult => LibraryShellTemplate.Bash,
      Description = "Shell template.",
      Required = true
    };

    return option;
  }
}
