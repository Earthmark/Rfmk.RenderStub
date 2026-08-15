using Microsoft.Extensions.DependencyInjection;
using Renderite.Shared;
using Rfmk.RenderStub.Util;

namespace Rfmk.RenderStub;

public static class HostApplicationBuilderExtensions
{
    public static void AddRenderStub(this IServiceCollection services)
    {
        services.AddSingleton<IMemoryPackerEntityPool, MemoryPackerEntityPool>();
        services.AddSingleton<IStdIo, StdIo>();
    }
}
