using System;
using System.CommandLine;

using Cicee.CiEnv;
using Cicee.Dependencies;

namespace Cicee.Commands;

internal static class ProjectRootOption
{
  private const string Description = "Project repository root directory";
  private const string commandName = "--project-root";
  private const string shortAlias = "-p";


  public static Option<string> Of(Func<string> getDefaultValue)
  {
    return new Option<string>(commandName, shortAlias)
    {
      DefaultValueFactory = argumentResult => getDefaultValue(), Description = Description, Required = true
    };
  }


  public static Option<string> Create(ICommandDependencies dependencies)
  {
    return Of(() => InferProjectRoot(dependencies));
  }

  public static Option<string?> CreateOptional(ICommandDependencies dependencies)
  {
    return new Option<string?>(commandName, shortAlias)
    {
      DefaultValueFactory = argumentResult => InferProjectRoot(dependencies),
      Description = Description,
      Required = false
    };
  }

  private static string InferProjectRoot(ICommandDependencies dependencies)
  {
    return ProjectMetadataLoader
      .InferProjectMetadataPath(
        dependencies.EnsureDirectoryExists,
        dependencies.EnsureFileExists,
        dependencies.TryLoadFileString,
        dependencies.CombinePath,
        dependencies.TryGetParentDirectory,
        dependencies.TryGetCurrentDirectory
      )
      .Bind(dependencies.TryGetParentDirectory)
      .BindFailure(_ => dependencies.TryGetCurrentDirectory())
      .IfFail(string.Empty);
  }
}
