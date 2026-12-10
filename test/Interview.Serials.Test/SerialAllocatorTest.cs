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
}
