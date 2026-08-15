using System.Buffers.Text;
using System.ComponentModel;
using System.Text;
using Cloudtoid.Interprocess;
using Microsoft.Extensions.Logging;
using Rfmk.RenderStub.Util;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Commands.Ipc;

[Description("Reads messages from an IPC queue")]
public sealed partial class IpcReaderCommand(
    IStdIo stdIo,
    ILoggerFactory loggerFactory,
    ILogger<IpcReaderCommand> logger) : AsyncCommand<IpcSettings>
{
    protected override async Task<int> ExecuteAsync(CommandContext context, IpcSettings settings,
        CancellationToken cancellationToken)
    {
        LogBindingToQueue(settings.QueueName, settings.Length);

        var countdown = MaybeCountdown.ZeroAsInactive(settings.MessageLimit);

        QueueFactory queueFactory = new(loggerFactory);
        QueueOptions opts = new(settings.QueueName, settings.Length);
        using var subscriber = queueFactory.CreateSubscriber(opts);

        await using var output = stdIo.StdOut();

        try
        {
            while (countdown.TryTake() && !cancellationToken.IsCancellationRequested)
            {
                var msg = subscriber.Dequeue(cancellationToken);

                LogReadingMessage(msg.Length);
                var message = settings.Kind switch
                {
                    IpcMessageKind.Text => Encoding.UTF8.GetString(msg.Span),
                    IpcMessageKind.Base64 => Base64Url.EncodeToString(msg.Span),
                    _ => throw new ArgumentOutOfRangeException(nameof(settings))
                };

                await output.WriteLineAsync(message.AsMemory(), cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
        }

        // Cancel is used to mark that we stop reading, we for sure want to still flush.
        await output.FlushAsync(CancellationToken.None);

        return 0;
    }

    [LoggerMessage(LogLevel.Debug, "Reading message of {size} bytes.")]
    partial void LogReadingMessage(int size);

    [LoggerMessage(LogLevel.Information, "Binding to queue '{queueName}' with length {length} as a reader")]
    partial void LogBindingToQueue(string queueName, long length);
}
