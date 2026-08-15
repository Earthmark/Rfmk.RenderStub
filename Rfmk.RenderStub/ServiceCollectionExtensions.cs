using Microsoft.Extensions.DependencyInjection;
using Rfmk.RenderStub.Util;

namespace Rfmk.RenderStub;

public static class ServiceCollectionExtensions
{
    public static void AddRenderStub(this IServiceCollection services)
    {
        services.AddSingleton<IStdIo, StdIo>();
    }
}
