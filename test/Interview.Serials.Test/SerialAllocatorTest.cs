using Interview.Serials;

namespace Interview.Serials.Test;

/// <summary>Starter tests for <see cref="SerialAllocator"/>. Add your own tests to this class.</summary>
public class SerialAllocatorTest
{
    /// <summary>An order that asks for 10 serial numbers from the pool 1 to 100 gets 1 to 10.</summary>
    [Fact]
    public void Allocate_PoolWithOneRange_ReturnsLowestSerials()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 100)]);

        var allocated = allocator.Allocate("order-a", 10);

        Assert.Equal([new SerialRange(1, 10)], allocated);
        Assert.Equal([new SerialRange(11, 100)], allocator.FreeRanges);
    }

    /// <summary>An order that asks for more serial numbers than the pool has throws, and the pool does not change.</summary>
    [Fact]
    public void Allocate_PoolTooSmall_ThrowsAndKeepsPool()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 5)]);

        Assert.Throws<InvalidOperationException>(() => allocator.Allocate("order-a", 6));

        Assert.Equal([new SerialRange(1, 5)], allocator.FreeRanges);
    }

    [Fact]
    public void Constructor_UnsortedOverlappingTouching_MergesAndKeepsCallerList()
    {
        List<SerialRange> input = [new(20, 30), new(1, 5), new(3, 10), new(11, 12), new(25, 26)];
        var copy = input.ToList();

        var allocator = new SerialAllocator(input);

        Assert.Equal([new SerialRange(1, 12), new SerialRange(20, 30)], allocator.FreeRanges);
        Assert.Equal(copy, input);
    }

    [Fact]
    public void Constructor_Empty_HasNoFreeRanges()
    {
        var allocator = new SerialAllocator([]);

        Assert.Empty(allocator.FreeRanges);
        Assert.Throws<InvalidOperationException>(() => allocator.Allocate("order-a", 1));
    }

    [Theory]
    [InlineData(-1, 5)]
    [InlineData(5, 4)]
    public void Constructor_InvalidRange_Throws(long start, long end)
    {
        Assert.Throws<ArgumentException>(() => new SerialAllocator([new SerialRange(start, end)]));
    }

    [Fact]
    public void Allocate_AcrossRanges_TakesLowestSerials()
    {
        var allocator = new SerialAllocator([new SerialRange(10, 12), new SerialRange(1, 3), new SerialRange(20, 100)]);

        var allocated = allocator.Allocate("order-a", 8);

        Assert.Equal([new SerialRange(1, 3), new SerialRange(10, 12), new SerialRange(20, 21)], allocated);
        Assert.Equal([new SerialRange(22, 100)], allocator.FreeRanges);
    }

    [Fact]
    public void Allocate_ExactPool_EmptiesPool()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 5), new SerialRange(7, 7)]);

        var allocated = allocator.Allocate("order-a", 6);

        Assert.Equal([new SerialRange(1, 5), new SerialRange(7, 7)], allocated);
        Assert.Empty(allocator.FreeRanges);
    }

    [Fact]
    public void Allocate_PoolTooSmall_MessageHasBothCounts()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 5)]);

        var error = Assert.Throws<InvalidOperationException>(() => allocator.Allocate("order-a", 6));

        Assert.Contains("6", error.Message);
        Assert.Contains("5", error.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(long.MinValue)]
    public void Allocate_CountBelowOne_Throws(long count)
    {
        var allocator = new SerialAllocator([new SerialRange(1, 5)]);

        Assert.Throws<ArgumentOutOfRangeException>(() => allocator.Allocate("order-a", count));
        Assert.Equal([new SerialRange(1, 5)], allocator.FreeRanges);
    }

    [Fact]
    public void Allocate_RetrySameCount_ReturnsSameRangesAndTakesNothing()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 100)]);

        var first = allocator.Allocate("order-a", 10);
        var second = allocator.Allocate("order-a", 10);

        Assert.Equal(first, second);
        Assert.Equal([new SerialRange(11, 100)], allocator.FreeRanges);
    }

    [Fact]
    public void Allocate_RetryDifferentCount_ThrowsWithOrderAndCounts()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 100)]);
        allocator.Allocate("order-a", 10);

        var error = Assert.Throws<InvalidOperationException>(() => allocator.Allocate("order-a", 7));

        Assert.Contains("order-a", error.Message);
        Assert.Contains("10", error.Message);
        Assert.Contains("7", error.Message);
        Assert.Equal([new SerialRange(11, 100)], allocator.FreeRanges);
    }

    [Fact]
    public void Allocate_RetryAfterPoolEmptied_StillReturnsSameRanges()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 10)]);
        var first = allocator.Allocate("order-a", 5);
        allocator.Allocate("order-b", 5);

        Assert.Equal(first, allocator.Allocate("order-a", 5));
    }

    [Fact]
    public void Release_ReturnsSerialsAndMerges()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 100)]);
        allocator.Allocate("order-a", 10);
        allocator.Allocate("order-b", 10);

        allocator.Release("order-a");

        Assert.Equal([new SerialRange(1, 10), new SerialRange(21, 100)], allocator.FreeRanges);

        allocator.Release("order-b");

        Assert.Equal([new SerialRange(1, 100)], allocator.FreeRanges);
    }

    [Fact]
    public void Release_ThenAllocateAgain_Works()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 100)]);
        allocator.Allocate("order-a", 10);
        allocator.Release("order-a");

        var again = allocator.Allocate("order-a", 20);

        Assert.Equal([new SerialRange(1, 20)], again);
    }

    [Fact]
    public void Release_UnknownOrder_ThrowsWithOrder()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 100)]);

        var error = Assert.Throws<InvalidOperationException>(() => allocator.Release("order-x"));

        Assert.Contains("order-x", error.Message);
    }

    [Fact]
    public void Release_Twice_Throws()
    {
        var allocator = new SerialAllocator([new SerialRange(1, 100)]);
        allocator.Allocate("order-a", 10);
        allocator.Release("order-a");

        Assert.Throws<InvalidOperationException>(() => allocator.Release("order-a"));
    }

    [Fact]
    public void FullRange_NoOverflow()
    {
        var allocator = new SerialAllocator([new SerialRange(0, long.MaxValue)]);

        var all = allocator.Allocate("order-a", long.MaxValue);

        Assert.Equal([new SerialRange(0, long.MaxValue - 1)], all);
        Assert.Equal([new SerialRange(long.MaxValue, long.MaxValue)], allocator.FreeRanges);

        allocator.Release("order-a");

        Assert.Equal([new SerialRange(0, long.MaxValue)], allocator.FreeRanges);
    }

    [Fact]
    public void Allocate_TooMuchFromHugePool_ReportsAvailableWithoutOverflow()
    {
        var allocator = new SerialAllocator([new SerialRange(0, 9), new SerialRange(long.MaxValue - 4, long.MaxValue)]);

        var error = Assert.Throws<InvalidOperationException>(() => allocator.Allocate("order-a", 16));

        Assert.Contains("15", error.Message);
    }

    [Fact]
    public void Allocate_Concurrent_NoSerialGivenTwice()
    {
        var allocator = new SerialAllocator([new SerialRange(0, 9_999)]);

        var results = new IReadOnlyList<SerialRange>[1000];
        Parallel.For(0, 1000, i => results[i] = allocator.Allocate($"order-{i}", 10));

        var serials = results.SelectMany(r => r).SelectMany(r => Enumerable.Range((int)r.Start, (int)r.Count)).ToList();
        Assert.Equal(10_000, serials.Count);
        Assert.Equal(10_000, serials.Distinct().Count());
        Assert.Empty(allocator.FreeRanges);
    }

    [Fact]
    public void Allocate_ConcurrentRetries_TakeOnce()
    {
        var allocator = new SerialAllocator([new SerialRange(0, 999)]);

        var results = new IReadOnlyList<SerialRange>[100];
        Parallel.For(0, 100, i => results[i] = allocator.Allocate("order-a", 10));

        Assert.All(results, r => Assert.Equal([new SerialRange(0, 9)], r));
        Assert.Equal([new SerialRange(10, 999)], allocator.FreeRanges);
    }
}
