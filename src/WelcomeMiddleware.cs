using System;
using System.CommandLine;
using System.Linq;
using System.Threading.Tasks;

namespace Cicee;

public static class WelcomeMiddleware
{
  public static Task InvokeAsync(ParseResult parseResult)
  {
    if (!RequiresRawOutput(parseResult))
    {
      Console.Out.Write(
        $"\n-- cicee (v{typeof(WelcomeMiddleware).Assembly.GetName().Version?.ToString(fieldCount: 3)}) --\n\n"
      );
    }

    return Task.CompletedTask;
  }


  public static bool RequiresRawOutput(ParseResult parseResult)
  {
    return IsLib() || IsMetaVersion();

    bool IsLib()
    {
      return parseResult.Tokens.FirstOrDefault()
        ?.Value == "lib";
    }

    bool IsMetaVersion()
    {
      return parseResult
        .Tokens.Select(token => token.Value)
        .Take(count: 2)
        .SequenceEqual(
          new[]
          {
            "meta",
            "version"
          }
        );
    }
  }
}
