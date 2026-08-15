using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Commands.Hosting;

public sealed class TypeRegistrar(HostApplicationBuilder builder) : ITypeRegistrar
{
    public void Register(Type service, Type implementation) =>
        builder.Services.AddSingleton(service, implementation);

    public void RegisterInstance(Type service, object implementation) =>
        builder.Services.AddSingleton(service, implementation);

    public void RegisterLazy(Type service, Func<object> factory) =>
        builder.Services.AddSingleton(service, _ => factory);

    public ITypeResolver Build() => new TypeResolver(builder.Build());

    private sealed class TypeResolver(IHost host) : ITypeResolver
    {
        public object? Resolve(Type? type) => type == null ? null : host.Services.GetService(type);
    }
}
