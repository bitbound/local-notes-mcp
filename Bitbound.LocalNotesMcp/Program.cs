using Bitbound.LocalNotesMcp.Configuration;
using Bitbound.LocalNotesMcp.Notes;
using Bitbound.LocalNotesMcp.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

NotesOptions options;
try
{
  options = NotesOptions.FromEnvironment();
}
catch (NotesConfigurationException ex)
{
  Console.Error.WriteLine(ex.Message);
  return 1;
}

try
{
  Directory.CreateDirectory(options.VaultPath);
}
catch (Exception ex)
{
  Console.Error.WriteLine($"Cannot create vault directory {options.VaultPath}: {ex.Message}");
  return 1;
}

var builder = Host.CreateApplicationBuilder(args);

// MCP stdio servers must send only JSON-RPC messages to stdout.
builder.Logging.ClearProviders();
builder.Logging.AddConsole(console => console.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Logging.SetMinimumLevel(options.LogLevel);

builder.Services.AddSingleton(options);
builder.Services.AddSingleton<NotePathResolver>();
builder.Services.AddSingleton<NoteStore>();
builder.Services.AddSingleton<NoteService>();
builder.Services.AddSingleton<ZvecSearchBackend>();
builder.Services.AddSingleton<NoteSearchService>();

var mcp = builder.Services.AddMcpServer()
  .WithStdioServerTransport()
  .WithTools<NotesReadTools>()
  .WithTools<VaultInstructionsReadTools>();

if (!options.ReadOnly)
{
  mcp.WithTools<NotesWriteTools>()
    .WithTools<VaultInstructionsWriteTools>();
}

var host = builder.Build();
await host.RunAsync();
return 0;
