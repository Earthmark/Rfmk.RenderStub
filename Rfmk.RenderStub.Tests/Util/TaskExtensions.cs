namespace Rfmk.RenderStub.Tests.Util;

public static class TaskExtensions
{
    public static async Task IgnoreCancelException(this Task task)
    {
        try
        {
            await task;
        }
        catch (TaskCanceledException)
        {
        }
    }

    public static async Task<T?> IgnoreCancelException<T>(this Task<T> task, T? val = default)
    {
        try
        {
            return await task;
        }
        catch (TaskCanceledException)
        {
        }

        return val;
    }
}
