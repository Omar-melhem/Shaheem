using Shahm.Platform.Cli;
using Shahm.Platform.Hosting;

// Operator commands run instead of the web host and never start the API.
if (args.Length > 0 && args[0] == BootstrapAdminCommand.Name)
    return await BootstrapAdminCommand.RunAsync(args[1..]);

var builder = WebApplication.CreateBuilder(args);
builder.AddShahmApi();

var app = builder.Build();
app.UseShahmApi();
await app.RunAsync();
return 0;

/// <summary>Entry point type, referenced by the integration test host.</summary>
public partial class Program;
