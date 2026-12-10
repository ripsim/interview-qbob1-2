namespace Interview.Serials.Merging;

/// <summary>Candidate implementation 1 of the merge in question 01.</summary>
public static class Merge1
{
    /// <summary>Merges ranges that overlap or touch.</summary>
    public static IReadOnlyList<SerialRange> Merge(IReadOnlyList<SerialRange> ranges)
    {
        var sorted = ranges as List<SerialRange> ?? ranges.ToList();
        sorted.Sort((a, b) => a.Start.CompareTo(b.Start));

        var merged = new List<SerialRange>();
        foreach (var range in sorted)
        {
            if (merged.Count > 0 && range.Start - 1 <= merged[^1].End)
            {
                merged[^1] = merged[^1] with { End = Math.Max(merged[^1].End, range.End) };
            }
            else
            {
                merged.Add(range);
            }
        }

        return merged;
    }
}
