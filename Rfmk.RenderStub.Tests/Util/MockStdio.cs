using Rfmk.RenderStub.Util;

namespace Rfmk.RenderStub.Tests.Util;

public class MockStdIn(Stream? input = null, Stream? output = null) : IStdIo
{
    public Stream StdIn() => input ?? throw new InvalidOperationException("No input stream provided");
    public Stream StdOut() => output ?? throw new InvalidOperationException("No output stream provided");
}
