using Interview.Serials.Merging;

namespace Interview.Serials;

/// <summary>Gives serial numbers from a pool to orders. Question 03 specifies the behavior.</summary>
/// <remarks>
/// All public members are thread safe: the order service calls one allocator from many requests at the
/// same time, so every read and write of the pool and of the allocations takes one lock.
/// </remarks>
public sealed class SerialAllocator
{
    private readonly object _gate = new();

    // The free serial numbers, ascending by Start, with no two ranges that overlap or touch.
    private List<SerialRange> _free;

    private readonly Dictionary<string, Allocation> _allocations = new(StringComparer.Ordinal);

    private sealed record Allocation(long Count, IReadOnlyList<SerialRange> Ranges);

    /// <summary>Makes an allocator whose pool holds the serial numbers in <paramref name="freeRanges"/>.</summary>
    public SerialAllocator(IReadOnlyList<SerialRange> freeRanges)
    {
        ArgumentNullException.ThrowIfNull(freeRanges);
        foreach (var range in freeRanges)
        {
            // Decision: the ticket says 0 <= Start <= End; an input that breaks this is a caller error.
            if (range is null)
            {
                throw new ArgumentException("A free range is null.", nameof(freeRanges));
            }

            if (range.Start < 0 || range.End < range.Start)
            {
                throw new ArgumentException(
                    $"The free range {range.Start}-{range.End} is not valid. A range needs 0 <= Start <= End.",
                    nameof(freeRanges));
            }
        }

        // Merge3 sorts a copy (OrderBy), so the caller's list does not change.
        _free = Merge3.Merge(freeRanges).ToList();
    }

    /// <summary>The serial numbers that no order holds.</summary>
    public IReadOnlyList<SerialRange> FreeRanges
    {
        get
        {
            lock (_gate)
            {
                // A copy, so a caller cannot see later changes or change the pool.
                return _free.ToArray();
            }
        }
    }

    /// <summary>Gives <paramref name="count"/> serial numbers to the order <paramref name="orderId"/>.</summary>
    public IReadOnlyList<SerialRange> Allocate(string orderId, long count)
    {
        ArgumentNullException.ThrowIfNull(orderId);
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);

        lock (_gate)
        {
            if (_allocations.TryGetValue(orderId, out var existing))
            {
                if (existing.Count != count)
                {
                    throw new InvalidOperationException(
                        $"The order '{orderId}' already holds {existing.Count} serial numbers. " +
                        $"The new request asks for {count}.");
                }

                // A retry after a timeout: same answer, nothing more from the pool.
                return existing.Ranges;
            }

            // The pool can hold 2^63 serial numbers (0 to long.MaxValue), which does not fit in a long,
            // so the available count is a ulong.
            var available = Available();
            if ((ulong)count > available)
            {
                throw new InvalidOperationException(
                    $"The order '{orderId}' asks for {count} serial numbers, but only {available} are available.");
            }

            // Decision: requirement 3 ("the count lowest free serial numbers") wins over the product owner's
            // note about one continuous range. The note is a preference; the ticket is the contract. Taking the
            // lowest numbers also keeps the pool compact. If the pool's lowest range is large enough, the order
            // gets one continuous range anyway.
            var taken = new List<SerialRange>();
            var remaining = (ulong)count;
            var index = 0;
            while (remaining > 0)
            {
                var range = _free[index];
                var size = Size(range);
                if (size <= remaining)
                {
                    taken.Add(range);
                    remaining -= size;
                    index++;
                }
                else
                {
                    // remaining < size <= 2^63, so remaining - 1 fits in a long and Start + remaining - 1 < End.
                    var end = range.Start + (long)(remaining - 1);
                    taken.Add(new SerialRange(range.Start, end));
                    _free[index] = range with { Start = end + 1 };
                    remaining = 0;
                }
            }

            _free.RemoveRange(0, index);

            // The free ranges do not touch, so the taken ranges do not touch: no merge is needed.
            var result = taken.AsReadOnly();
            _allocations[orderId] = new Allocation(count, result);
            return result;
        }
    }

    /// <summary>Returns the serial numbers of the order <paramref name="orderId"/> to the pool.</summary>
    public void Release(string orderId)
    {
        ArgumentNullException.ThrowIfNull(orderId);

        lock (_gate)
        {
            if (!_allocations.Remove(orderId, out var allocation))
            {
                throw new InvalidOperationException($"The order '{orderId}' holds no serial numbers.");
            }

            _free = Merge3.Merge([.. _free, .. allocation.Ranges]).ToList();
        }
    }

    private ulong Available()
    {
        ulong total = 0;
        foreach (var range in _free)
        {
            // The free ranges do not overlap and are inside 0..long.MaxValue, so the total is at most 2^63.
            total += Size(range);
        }

        return total;
    }

    // SerialRange.Count overflows for 0..long.MaxValue, so the size is computed as a ulong.
    private static ulong Size(SerialRange range) => (ulong)(range.End - range.Start) + 1;
}
