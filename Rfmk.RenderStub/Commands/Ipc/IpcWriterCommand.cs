using System.ComponentModel;
using Cloudtoid.Interprocess;
using Rfmk.RenderStub.Util;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Commands.Ipc;

public sealed class IpcWriterCommand(IStdIo stdIo) : Command<IpcWriterCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "<queueName>")]
        [Description("The name of the IPC queue to connect to")]
        public string QueueName { get; set; } = string.Empty;

        [CommandOption("-l|--length")]
        [DefaultValue(0x800000)]
        [Description(
            "The length of the queue, all messages must be smaller than this length. The default value is the default Resonite queue length.")]
        public long Length { get; set; } = 0x800000;

        [CommandOption("-c|--chunk-size")]
        [DefaultValue(0x4000)]
        [Description(
            "The size in bytes of chunks to read or write. This must be smaller than the queue length. Messages may be smaller than this depending on stdin, but they will never be larger.")]
        public long ChunkSize { get; set; } = 0x4000;
    }

    protected override int Execute(CommandContext context, Settings settings,
        CancellationToken cancellationToken)
    {
        QueueFactory queueFactory = new();
        QueueOptions opts = new(settings.QueueName, settings.Length);

        using var publisher = queueFactory.CreatePublisher(opts);
        using var input = stdIo.StdIn();
        var buffer = new byte[settings.ChunkSize];

        while (!cancellationToken.IsCancellationRequested)
        {
            var len = input.Read(buffer);
            publisher.TryEnqueue(buffer.AsSpan()[..len]);
        }

        return 0;
    }
}
