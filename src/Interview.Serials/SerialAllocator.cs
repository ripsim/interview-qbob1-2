namespace Interview.Serials;

/// <summary>Gives serial numbers from a pool to orders. Question 03 specifies the behavior.</summary>
public sealed class SerialAllocator
{
    /// <summary>Makes an allocator whose pool holds the serial numbers in <paramref name="freeRanges"/>.</summary>
    public SerialAllocator(IReadOnlyList<SerialRange> freeRanges)
    {
        throw new NotImplementedException();
    }

    /// <summary>The serial numbers that no order holds.</summary>
    public IReadOnlyList<SerialRange> FreeRanges => throw new NotImplementedException();

    /// <summary>Gives <paramref name="count"/> serial numbers to the order <paramref name="orderId"/>.</summary>
    public IReadOnlyList<SerialRange> Allocate(string orderId, long count)
    {
        throw new NotImplementedException();
    }

    /// <summary>Returns the serial numbers of the order <paramref name="orderId"/> to the pool.</summary>
    public void Release(string orderId)
    {
        throw new NotImplementedException();
    }
}
