using Microsoft.Extensions.Hosting;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Commands.Hosting;

public static class HostApplicationBuilderExtensions
{
    extension(HostApplicationBuilder builder)
    {
        public ITypeRegistrar ToRegistrar() => new TypeRegistrar(builder);
    }
}
