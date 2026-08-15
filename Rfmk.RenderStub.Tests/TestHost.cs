using Microsoft.Extensions.Hosting;

namespace Rfmk.RenderStub.Tests;

public static class TestHost
{
    public static HostApplicationBuilder CreateHost() =>
        Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings
        {
            EnvironmentName = "Test",
            // We don't use these for tests, and it takes time.
            DisableDefaults = true,
        });
}
