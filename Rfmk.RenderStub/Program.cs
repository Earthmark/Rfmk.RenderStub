using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rfmk.RenderStub;
using Rfmk.RenderStub.Commands;
using Rfmk.RenderStub.Commands.Hosting;
using Spectre.Console.Cli;

var builder = Host.CreateApplicationBuilder(args);

// Stdout is used for sending messages, always route log messages to stderr.
builder.Logging.AddConsole(opts => opts.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services.AddRenderStub();

var app = new CommandApp(builder.ToRegistrar());

app.ConfigureApp();

return app.Run(args);
