using System.CommandLine;
using System.Threading.Tasks;

using Cicee.Commands;

namespace Cicee;

internal static class Program
{
  public static async Task<int> Main(string[] args)
  {
    RootCommand rootCommand = CiceeRootCommand.Create();
    var parseResult = rootCommand
      .Parse(args);

    await WelcomeMiddleware.InvokeAsync(parseResult);

    int exitCode = await parseResult
      .InvokeAsync(
        new InvocationConfiguration
        {
          EnableDefaultExceptionHandler = true
        }
      );

    return exitCode;
  }
}
