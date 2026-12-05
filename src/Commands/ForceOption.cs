using System.CommandLine;

namespace Cicee.Commands;

public static class ForceOption
{
  public static Option<bool> Create()
  {
    return new Option<bool>(
      name: "--force",
      "-f"
    )
    {
      Description = "Force writing files. Overwrites files which already exist.",
      DefaultValueFactory = argumentResult => false,
      Required = false
    };
  }
}
