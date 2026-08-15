using Microsoft.Extensions.Hosting;
using Rfmk.RenderStub;
using Rfmk.RenderStub.Commands;
using Rfmk.RenderStub.Commands.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddRenderStub();

var app = builder.BuildCommandApp();

app.ConfigureApp();

app.Run(args);
