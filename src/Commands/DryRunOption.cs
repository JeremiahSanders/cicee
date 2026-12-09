using System;
using System.CommandLine;

namespace Cicee.Commands;

public static class DryRunOption
{
  public static Option<bool> Of(Func<bool> getDefaultValue)
  {
    return new Option<bool>(
      name: "--dry-run",
      "-d"
    )
    {
      DefaultValueFactory = argumentResult => getDefaultValue(),
      Description = "Execute a 'dry run', i.e., skip writing files and similar destructive steps."
    };
  }

  public static Option<bool> Create(bool defaultValue = false)
  {
    return Of(() => defaultValue);
  }
}
