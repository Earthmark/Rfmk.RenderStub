using Microsoft.Extensions.DependencyInjection;
using Rfmk.RenderStub.Commands.Hosting;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Testing;

namespace Rfmk.RenderStub.Tests.Commands.Hosting;

public class TypeRegistrarTests
{
    private interface IExitCodeSource
    {
        int ExitCode { get; }
    }

    private sealed class ExitCodeSource : IExitCodeSource
    {
        public int ExitCode { get; init; }
    }

    private sealed class ExampleCommand(IExitCodeSource exitSource) : Command
    {
        protected override int Execute(CommandContext context, CancellationToken cancellationToken) =>
            exitSource.ExitCode;
    }

    [Fact]
    public void ToRegistrar_ServicesInHost_CommandLoadsServices()
    {
        const int expectedCode = 42;

        var host = TestHost.CreateHost();
        host.Services.AddSingleton<IExitCodeSource>(new ExitCodeSource { ExitCode = expectedCode });
        var app = new CommandAppTester(host.ToRegistrar());
        app.SetDefaultCommand<ExampleCommand>();

        // This would except if IExample was not injected
        var result = app.Run();

        Assert.Equal(expectedCode, result.ExitCode);
    }
}
