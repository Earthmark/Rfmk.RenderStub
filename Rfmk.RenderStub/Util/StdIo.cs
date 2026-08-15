namespace Rfmk.RenderStub.Util;

public interface IStdIo
{
    Stream StdIn();
    Stream StdOut();
}

public sealed class StdIo : IStdIo
{
    public Stream StdIn() => Console.OpenStandardInput();
    public Stream StdOut() => Console.OpenStandardOutput();
}
