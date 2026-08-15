using System.Text;
using Rfmk.RenderStub.Commands.Ipc;
using Rfmk.RenderStub.Tests.Util;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Tests.Commands.Ipc;

public class IpcCommandTests
{
    [Fact]
    public async Task IpcInterconnect_SendString_MessageIdentical()
    {
        const string expected = "Hello, World!";

        using var outputBuffer = new MemoryStream();
        using var inputBuffer = new MemoryStream(Encoding.UTF8.GetBytes(expected));

        var stopTokenSource = new CancellationTokenSource(100);

        var pipeClosed = RunIpcPipe(inputBuffer, outputBuffer, "test-queue", stopTokenSource.Token);

        while (outputBuffer.Length == 0)
        {
            await Task.Delay(1, TestContext.Current.CancellationToken);
        }

        await stopTokenSource.CancelAsync();
        await pipeClosed;

        var actual = Encoding.UTF8.GetString(outputBuffer.ToArray());

        Assert.Equal(expected, actual);
    }

    private static async Task RunIpcPipe(Stream input, Stream output, string queueName,
        CancellationToken cancellationToken)
    {
        ICommand<IpcReaderCommand.Settings> reader = new IpcReaderCommand(new MockStdIn(output: output));
        ICommand<IpcWriterCommand.Settings> writer = new IpcWriterCommand(new MockStdIn(input: input));

        var readerTask = Task.Run(() => reader.ExecuteAsync(null!, new IpcReaderCommand.Settings
        {
            QueueName = queueName
        }, cancellationToken));
        var writerTask = Task.Run(() => writer.ExecuteAsync(null!, new IpcWriterCommand.Settings
        {
            QueueName = queueName
        }, cancellationToken));

        await readerTask.IgnoreCancelException();
        await writerTask.IgnoreCancelException();
    }
}
