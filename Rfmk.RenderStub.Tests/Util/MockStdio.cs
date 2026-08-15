using Rfmk.RenderStub.Util;

namespace Rfmk.RenderStub.Tests.Util;

public class MockStdIo(TextReader? input = null, TextWriter? output = null) : IStdIo
{
    public TextReader StdIn() => input ?? throw new InvalidOperationException("No input stream provided");
    public TextWriter StdOut() => output ?? throw new InvalidOperationException("No output stream provided");
}
