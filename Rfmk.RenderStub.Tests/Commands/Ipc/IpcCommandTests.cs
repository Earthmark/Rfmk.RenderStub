using Microsoft.Extensions.DependencyInjection;
using Rfmk.RenderStub.Commands.Hosting;
using Rfmk.RenderStub.Commands.Ipc;
using Rfmk.RenderStub.Tests.Util;
using Rfmk.RenderStub.Util;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Testing;

namespace Rfmk.RenderStub.Tests.Commands.Ipc;

public class IpcCommandTests
{
    // All of these tests can be left waiting forever, the timeout prevents hanging CI.

    private const string HelloWorldBase64 = "SGVsbG8gV29ybGQh";

    [Fact(Timeout = 3000)]
    public async Task IpcInterconnect_SendString_MessageIdentical()
    {
        var messages = await SendIpcMessages([HelloWorldBase64], TestContext.Current.CancellationToken,
            expectedMessages: 1);

        Assert.Equal(HelloWorldBase64, messages[0]);
    }

    [Fact(Timeout = 3000)]
    public async Task IpcInterconnect_SendManyStrings_AllMessagesMakeIt()
    {
        var messages = await SendIpcMessages([.. Enumerable.Repeat(HelloWorldBase64, 50)],
            TestContext.Current.CancellationToken,
            length: 24,
            delayRead: true, expectedMessages: 50);

        Assert.Equal(50, messages.Length);
        Assert.Equal(HelloWorldBase64, messages[0]);
        Assert.Equal(HelloWorldBase64, messages[49]);
    }

    [Fact(Timeout = 3000)]
    public async Task IpcInterconnect_MessageTooLong_SkipsLongMessages()
    {
        const string expected = "Smol";
        const string tooLong = "This message is too long to fit in the buffer";

        var messages = await SendIpcMessages([expected, tooLong, expected, tooLong, expected],
            TestContext.Current.CancellationToken,
            length: 24, kind: IpcMessageKind.Text,
            delayWrite: true, expectedMessages: 3);

        Assert.Equal(3, messages.Length);
        Assert.Equal(expected, messages[0]);
        Assert.Equal(expected, messages[1]);
        Assert.Equal(expected, messages[2]);
    }

    [Fact(Timeout = 3000)]
    public async Task IpcInterconnect_InvalidBase64Message_SkipsInvalidMessages()
    {
        string[] inputs =
        [
            HelloWorldBase64,
            ":)", // Non-base64 symbols
            HelloWorldBase64,
            "AAAAab", // Byte partially provided
            HelloWorldBase64
        ];

        var messages = await SendIpcMessages(inputs,
            TestContext.Current.CancellationToken, length: 24, kind: IpcMessageKind.Base64, expectedMessages: 3);

        Assert.Equal(3, messages.Length);
        Assert.Equal(HelloWorldBase64, messages[0]);
        Assert.Equal(HelloWorldBase64, messages[1]);
        Assert.Equal(HelloWorldBase64, messages[2]);
    }

    [Fact(Timeout = 3000)]
    public async Task IpcInterconnect_EmptyMessages_AreInOutput()
    {
        string[] inputs =
        [
            HelloWorldBase64,
            "",
            HelloWorldBase64,
        ];

        var messages = await SendIpcMessages(inputs,
            TestContext.Current.CancellationToken,
            length: 24, kind: IpcMessageKind.Base64, expectedMessages: 3);

        Assert.Equal(3, messages.Length);
        Assert.Equal(HelloWorldBase64, messages[0]);
        Assert.Equal("", messages[1]);
        Assert.Equal(HelloWorldBase64, messages[2]);
    }

    private static async Task<string[]> SendIpcMessages(string[] input,
        CancellationToken cancellationToken,
        long expectedMessages,
        long? length = null,
        IpcMessageKind? kind = null,
        bool delayWrite = false,
        bool delayRead = false)
    {
        // Queue names are global, make some up randomly.
        var queueName = Guid.NewGuid().ToString();

        List<string> argList = [queueName];
        if (length != null) argList.AddRange(["-l", $"{length}"]);
        if (kind != null) argList.AddRange(["-m", $"{kind}"]);
        var args = argList.ToArray();

        var readerTask = Task.Run(async () =>
        {
            if (delayRead) await Task.Delay(5, cancellationToken);
            var outputWriter = new StringWriter();
            outputWriter.NewLine = "\n";

            var result = await RunCommandAsync<IpcReaderCommand>(new MockStdIo(output: outputWriter),
                [.. args, "--message-limit", $"{expectedMessages}"], cancellationToken);
            Assert.Equal(0, result.ExitCode);

            var messages = outputWriter.ToString().Split("\n");
            // The reader appends an extra newline to the end.
            return messages[..^1];
        }, cancellationToken);

        var writerTask = Task.Run(async () =>
        {
            if (delayWrite) await Task.Delay(10, cancellationToken);
            using var inputReader = new StringReader(string.Join("\n", input));

            var result = await RunCommandAsync<IpcWriterCommand>(new MockStdIo(input: inputReader),
                [.. args, "--message-limit", $"{input.Length}"], cancellationToken);
            Assert.Equal(0, result.ExitCode);
        }, cancellationToken);

        await writerTask;
        return await readerTask;
    }

    private static Task<CommandAppResult> RunCommandAsync<T>(MockStdIo stdio, string[] args,
        CancellationToken cancellationToken)
        where T : class, ICommand
    {
        var host = TestHost.CreateHost();
        host.Services.AddSingleton<IStdIo>(stdio);
        var tester = new CommandAppTester(host.ToRegistrar());
        tester.SetDefaultCommand<T>();
        return tester.RunAsync(args, cancellationToken);
    }
}
