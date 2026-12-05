using System.CommandLine;
using System.CommandLine.Parsing;

namespace Cicee.Commands.Meta.CiEnv.Variables;

internal static class VariablesOptions
{
  private const string NameOptionName = "--name";
  private const string NameOptionShort = "-n";
  private const string NameOptionDescription = "Environment variable name.";


  public static Option<string?> CreateDefaultValueOption()
  {
    const string optionVerbose = "--defaultValue";
    const string optionName = "--default";
    const string optionShort = "-v";
    const string optionDescription = "Default environment variable value.";

    return new Option<string?>(
      optionName,
      optionVerbose,
      optionShort
    )
    {
      DefaultValueFactory = argumentResult => null, Description = optionDescription
    };
  }

  private static void ValidateRequiredName(OptionResult result)
  {
    if (string.IsNullOrWhiteSpace(result.GetValueOrDefault<string?>()))
    {
      result.AddError(errorMessage: "Name is required.");
    }
  }

  public static Option<string> CreateNameRequired(string? description = null)
  {
    Option<string> option = new(
      NameOptionName,
      NameOptionShort
    )
    {
      Description = description ?? NameOptionDescription, Required = true
    };
    option.Validators.Add(ValidateRequiredName);

    return option;
  }

  public static Option<string?> CreateNameOptional(string? description = null)
  {
    return new Option<string?>(
      NameOptionName,
      NameOptionShort
    )
    {
      DefaultValueFactory = argumentResult => null, Description = description ?? NameOptionDescription, Required = false
    };
  }
}
