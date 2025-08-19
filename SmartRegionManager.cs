using System;
using System.Buffers;
using System.Collections.Generic;

/// <summary>
/// Entry point for creating named regions.
/// </summary>
public static class SmartRegionManager
{
    public static SmartRegion CreateRegion(string name) => new SmartRegion(name);
}

/// <summary>
/// A memory region that groups allocations (objects and buffers).
/// When disposed, all buffers are returned to the pool and
/// object references are cleared in O(1) time.
/// </summary>
public class SmartRegion : IDisposable
{
    private readonly List<object> _objects = new();
    private readonly List<IDisposable> _owners = new();
    private bool _disposed;

    public string Name { get; }
    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    /// <summary>
    /// Returns the count of tracked objects (for diagnostics/testing).
    /// </summary>
    public int AllocatedObjectsCount => _objects.Count;

    /// <summary>
    /// Returns the count of pooled buffers tracked in this region.
    /// </summary>
    public int AllocatedBuffersCount => _owners.Count;

    public SmartRegion(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Allocate and track a new object of type T.
    /// </summary>
    public T Create<T>() where T : new()
    {
        EnsureNotDisposed();
        var obj = new T();
        _objects.Add(obj);
        return obj;
    }

    /// <summary>
    /// Rent a buffer from the shared pool and track its owner.
    /// Caller is expected to use owner.Memory.Span.
    /// </summary>
    public IMemoryOwner<T> AllocateBuffer<T>(int length) where T : struct
    {
        EnsureNotDisposed();
        var owner = MemoryPool<T>.Shared.Rent(length);
        _owners.Add(owner);
        return owner;
    }

    /// <summary>
    /// Free all rented buffers and clear tracked objects.
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        foreach (var owner in _owners)
        {
            owner.Dispose(); // returns buffer to pool
        }
        _owners.Clear();

        _objects.Clear();
    }

    private void EnsureNotDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException($"Region '{Name}' has already been disposed.");
    }
}
