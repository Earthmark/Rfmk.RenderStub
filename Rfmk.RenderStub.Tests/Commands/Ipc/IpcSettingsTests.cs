using Rfmk.RenderStub.Commands.Hosting;
using Rfmk.RenderStub.Commands.Ipc;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Testing;

namespace Rfmk.RenderStub.Tests.Commands.Ipc;

public class IpcSettingsTests
{
    [Fact]
    public void Validate_MinimumArgs_Success()
    {
        var result = RunAndThrow("tst");
        Assert.Equal(0, result.ExitCode);
    }
    
    [Fact]
    public void Validate_ValidArgs_Success()
    {
        var result = RunAndThrow("tst", "-l", "0xff00", "-m", "text", "--message-limit", "20");
        Assert.Equal(0, result.ExitCode);
    }
    
    [Fact]
    public void Validate_QueueTooShort_Error()
    {
        var result = RunAndThrow("tst", "-l", "8");
        Assert.Contains("24 bytes", result.Output);
        Assert.Equal(-1, result.ExitCode);
    }
    
    [Fact]
    public void Validate_QueueMisaligned_Error()
    {
        var result = RunAndThrow("tst", "-l", "27");
        Assert.Contains("multiple of 8", result.Output);
        Assert.Equal(-1, result.ExitCode);
    }
    
    private sealed class MockCommand : Command<IpcSettings>
    {
        protected override int Execute(CommandContext context, IpcSettings settings,
            CancellationToken cancellationToken)
            => 0;
    }

    private static CommandAppResult RunAndThrow(params string[] args)
    {
        var host = TestHost.CreateHost();
        var tester = new CommandAppTester(host.ToRegistrar());
        tester.SetDefaultCommand<MockCommand>();
        return tester.Run(args);
    }
}
