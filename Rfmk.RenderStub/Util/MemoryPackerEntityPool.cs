using System.Collections.Concurrent;
using Renderite.Shared;

namespace Rfmk.RenderStub.Util;

public sealed class MemoryPackerEntityPool : IMemoryPackerEntityPool
{
    private readonly ConcurrentDictionary<Type, Bag> _bags = new();

    private abstract record Bag;

    private sealed record Bag<T>(ConcurrentBag<T> Holder) : Bag;

    private Bag<T> GetBag<T>() => (Bag<T>)_bags.GetOrAdd(typeof(T), static _ => new Bag<T>([]));

    public T Borrow<T>() where T : class, IMemoryPackable, new() => GetBag<T>().Holder.TryTake(out var result) ? result : new T();

    public void Return<T>(T value) where T : class, IMemoryPackable, new()
    {
        var bag = GetBag<T>();
        if (bag.Holder.Count < 100)
        {
            bag.Holder.Add(value);
        }
    }
}
