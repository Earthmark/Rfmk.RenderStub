using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Commands.Hosting;

/// <summary>
/// An adapter from a host application builder to a Spectre type registrar.
///
/// The builder is consumed by this call and should not be used afterward.
/// </summary>
/// <param name="builder">The builder to be used for service resolution by Spectre, and that is to be consumed.</param>
public sealed class TypeRegistrar(HostApplicationBuilder builder) : ITypeRegistrar
{
    void ITypeRegistrar.Register(Type service, Type implementation) =>
        builder.Services.AddSingleton(service, implementation);

    void ITypeRegistrar.RegisterInstance(Type service, object implementation) =>
        builder.Services.AddSingleton(service, implementation);

    void ITypeRegistrar.RegisterLazy(Type service, Func<object> factory) =>
        builder.Services.AddSingleton(service, _ => factory());

    ITypeResolver ITypeRegistrar.Build() => new TypeResolver(builder.Build());

    private sealed class TypeResolver(IHost host) : ITypeResolver, IDisposable
    {
        public object? Resolve(Type? type) => type == null ? null : host.Services.GetService(type);
        public void Dispose() => host.Dispose();
    }
}
