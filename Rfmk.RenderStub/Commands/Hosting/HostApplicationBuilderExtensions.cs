using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Commands.Hosting;

public static class HostApplicationBuilderExtensions
{
    extension(HostApplicationBuilder builder)
    {
        public CommandApp BuildCommandApp()
        {
            var registrar = new TypeRegistrar(builder);
            builder.Services.AddSingleton<ITypeRegistrar>(registrar);
            return new CommandApp(registrar);
        }
    }
}
