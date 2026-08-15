using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Commands.Ipc;

public enum IpcMessageKind
{
    Text,
    Base64
}

public sealed class IpcSettings : CommandSettings
{
    [CommandArgument(0, "<queueName>")]
    [Description("The name of the IPC queue to connect to")]
    public string QueueName { get; set; } = "";

    [CommandOption("-l|--length")]
    [DefaultValue(0x800000L)]
    [Description(
        "The length of the queue, must be a multiple of 8, all messages must be smaller than this length. The default length is 0x800000, the default Resonite queue length.")]
    public long Length { get; set; }

    [CommandOption("-m|--message-kind")]
    [DefaultValue(IpcMessageKind.Base64)]
    [Description("The kind of message being sent over the IPC queue (Text or Base64)")]
    public IpcMessageKind Kind { get; set; }

    [CommandOption("--message-limit")]
    [DefaultValue(0UL)]
    [Description("The maximum number of messages to process before the tool disconnected, or 0 for no limit")]
    public ulong MessageLimit { get; set; }
    
    public override ValidationResult Validate()
    {
        if (Length < 24)
        {
            return ValidationResult.Error("Length must be at least 24 bytes.");
        }

        if (Length % 8 != 0)
        {
            return ValidationResult.Error("Length must be a multiple of 8.");
        }

        return ValidationResult.Success();
    }
}
