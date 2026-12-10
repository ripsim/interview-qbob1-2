namespace Interview.Serials.Merging;

/// <summary>Candidate implementation 4 of the merge in question 01.</summary>
public static class Merge4
{
    /// <summary>Merges ranges that overlap or touch.</summary>
    public static IReadOnlyList<SerialRange> Merge(IReadOnlyList<SerialRange> ranges)
    {
        var merged = new List<SerialRange>();

        foreach (var range in ranges.OrderBy(r => r.Start))
        {
            var last = merged.Count > 0 ? merged[^1] : null;
            if (last is not null && range.Start <= last.End + 1)
            {
                merged[^1] = last with { End = Math.Max(last.End, range.End) };
            }
            else
            {
                merged.Add(range);
            }
        }

        return merged;
    }
}
