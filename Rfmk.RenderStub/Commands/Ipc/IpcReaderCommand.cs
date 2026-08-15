using System.ComponentModel;
using Cloudtoid.Interprocess;
using Rfmk.RenderStub.Util;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Commands.Ipc;

public sealed class IpcReaderCommand(IStdIo stdIo) : Command<IpcReaderCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "<queueName>")]
        [Description("The name of the IPC queue to connect to")]
        public string QueueName { get; set; } = string.Empty;
        
        [CommandOption("-l|--length")]
        [DefaultValue(0x800000)]
        [Description(
            "The length of the queue, all messages must be smaller than this length. The default length is 0x800000, the default Resonite queue length.")]
        public long Length { get; set; } = 0x800000;
    }

    protected override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        QueueFactory queueFactory = new();
        QueueOptions opts = new(settings.QueueName, settings.Length);

        using var subscriber = queueFactory.CreateSubscriber(opts);
        using var output = stdIo.StdOut();
        while (!cancellationToken.IsCancellationRequested)
        {
            output.Write(subscriber.Dequeue(cancellationToken).Span);
        }

        return 0;
    }
}
