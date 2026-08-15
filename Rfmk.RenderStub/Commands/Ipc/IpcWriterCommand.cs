using System.Buffers.Text;
using System.ComponentModel;
using System.Text;
using Cloudtoid.Interprocess;
using Microsoft.Extensions.Logging;
using Rfmk.RenderStub.Util;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Commands.Ipc;

[Description("Writes messages to an IPC queue")]
public sealed partial class IpcWriterCommand(
    IStdIo stdIo,
    ILoggerFactory loggerFactory,
    ILogger<IpcWriterCommand> logger) : AsyncCommand<IpcSettings>
{
    protected override async Task<int> ExecuteAsync(CommandContext context, IpcSettings settings,
        CancellationToken cancellationToken)
    {
        LogBindingToQueue(settings.QueueName, settings.Length);

        var countdown = MaybeCountdown.ZeroAsInactive(settings.MessageLimit);

        QueueFactory queueFactory = new(loggerFactory);
        QueueOptions opts = new(settings.QueueName, settings.Length);
        using var publisher = queueFactory.CreatePublisher(opts);

        using var input = stdIo.StdIn();

        try
        {
            while (countdown.TryTake() && !cancellationToken.IsCancellationRequested)
            {
                var msg = await input.ReadLineAsync(cancellationToken);
                if (msg == null) break;

                if (settings.Kind == IpcMessageKind.Base64 && !Base64Url.IsValid(msg))
                {
                    LogInputStringBase64ParseError(msg);
                    continue;
                }

                var binaryMessage = settings.Kind switch
                {
                    IpcMessageKind.Text => Encoding.UTF8.GetBytes(msg),
                    IpcMessageKind.Base64 => Base64Url.DecodeFromChars(msg),
                    _ => throw new ArgumentOutOfRangeException(nameof(settings))
                };

                if (binaryMessage.Length > settings.Length - 8)
                {
                    LogInputStringTooLongParseError(msg, binaryMessage.Length);
                    continue;
                }

                LogSendingMessage(binaryMessage.Length);

                while (!publisher.TryEnqueue(binaryMessage))
                {
                    await Task.Delay(1, cancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
        }

        return 0;
    }

    [LoggerMessage(LogLevel.Warning, "Input string was not base64, message ignored: {msg}")]
    partial void LogInputStringBase64ParseError(string msg);

    [LoggerMessage(LogLevel.Warning,
        "Input string encoded size ({encodedSize} bytes) was longer than the channel limit, message ignored: {msg}")]
    partial void LogInputStringTooLongParseError(string msg, int encodedSize);

    [LoggerMessage(LogLevel.Debug, "Sending message of {size} bytes")]
    partial void LogSendingMessage(int size);

    [LoggerMessage(LogLevel.Information, "Binding to queue '{queueName}' with length {length} as a writer")]
    partial void LogBindingToQueue(string queueName, long length);
}
