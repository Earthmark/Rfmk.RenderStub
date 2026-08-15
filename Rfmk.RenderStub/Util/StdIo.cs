namespace Rfmk.RenderStub.Util;

public interface IStdIo
{
    TextReader StdIn();
    TextWriter StdOut();
}

public sealed class StdIo : IStdIo
{
    public TextReader StdIn()
    {
        return Console.In;
    }

    public TextWriter StdOut()
    {
        Console.Out.NewLine = "\n";
        return Console.Out;
    }
}
