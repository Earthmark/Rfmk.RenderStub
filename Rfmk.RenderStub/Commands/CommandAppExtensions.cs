using Rfmk.RenderStub.Commands.Ipc;
using Spectre.Console.Cli;

namespace Rfmk.RenderStub.Commands;

public static class CommandAppExtensions
{
    extension(ICommandApp app)
    {
        public void ConfigureApp() => app.Configure(c =>
        {
            c.Settings.ApplicationName = "rndr-stub";
            c.AddBranch("ipc", ipc =>
            {
                ipc.AddCommand<IpcWriterCommand>("write");
                ipc.AddCommand<IpcReaderCommand>("read");
            });
        });
    }
}
