namespace Interview.Serials;

/// <summary>A block of serial numbers. <paramref name="Start"/> and <paramref name="End"/> are both in the block.</summary>
/// <param name="Start">The first serial number, 0 or more.</param>
/// <param name="End">The last serial number, equal to or more than <paramref name="Start"/>.</param>
public sealed record SerialRange(long Start, long End)
{
    /// <summary>The number of serial numbers in the block.</summary>
    public long Count => End - Start + 1;
}
