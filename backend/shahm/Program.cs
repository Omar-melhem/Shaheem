using Shahm.Platform.Cli;
using Shahm.Platform.Hosting;

// Operator commands run instead of the web host and never start the API.
if (args.Length > 0 && args[0] == BootstrapAdminCommand.Name)
    return await BootstrapAdminCommand.RunAsync(args[1..]);

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.AddShahmApi();

    var app = builder.Build();
    app.UseShahmApi();
    await app.RunAsync();
    return 0;
}
catch (Exception ex) when (Environment.ProcessId == 1 && ex is not (OperationCanceledException or HostAbortedException))
{
    // Only as PID 1 (the container entry point): there the runtime's abort signal for an unhandled
    // exception is ignored, so a refused configuration would leave the process hanging "up" instead of
    // failing the deploy. Exit with status 1 instead. Elsewhere (tests, local runs) the exception surfaces
    // normally. The message names configuration keys and reasons only (validation never echoes values).
    Console.Error.WriteLine($"Startup or host failure ({ex.GetType().Name}): {ex.Message}");
    return 1;
}

/// <summary>Entry point type, referenced by the integration test host.</summary>
public partial class Program;
