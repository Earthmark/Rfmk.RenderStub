namespace Rfmk.RenderStub.Util;

/// <summary>
/// A counter that decrements from an initial limit, but that may also have no limit.
///
/// This class is not thread safe.
/// </summary>
/// <param name="limit">The number of takes allowed before completion, or null for no limit.</param>
public sealed class MaybeCountdown(ulong? limit)
{
    private ulong? _remaining = limit;

    public bool Completed => _remaining is 0;

    /// <summary>
    /// Creates a countdown where 0 is also no limit, otherwise the counter would be immediately completed.
    /// </summary>
    /// <param name="limit">The number of takes allowed, or 0 for no limit.</param>
    public static MaybeCountdown ZeroAsInactive(ulong limit) => new(limit == 0 ? null : limit);

    /// <summary>
    /// Attempts to take one from the countdown, returning true if the countdown was not completed before.
    /// </summary>
    /// <returns>True if one was taken from the countdown.</returns>
    public bool TryTake()
    {
        // We successfully took from the countdown if it was not completed beforehand.
        var hasMore = !Completed;
        if (_remaining is > 0)
        {
            _remaining--;
        }
        return hasMore;
    }
}
