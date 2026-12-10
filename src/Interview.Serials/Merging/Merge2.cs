namespace Interview.Serials.Merging;

/// <summary>Candidate implementation 2 of the merge in question 01.</summary>
public static class Merge2
{
    /// <summary>Merges ranges that overlap or touch.</summary>
    public static IReadOnlyList<SerialRange> Merge(IReadOnlyList<SerialRange> ranges)
    {
        var merged = new List<SerialRange>();
        SerialRange? current = null;

        foreach (var range in ranges.OrderBy(r => r.Start))
        {
            if (current is null)
            {
                current = range;
            }
            else if (range.Start - 1 <= current.End)
            {
                current = current with { End = range.End };
            }
            else
            {
                merged.Add(current);
                current = range;
            }
        }

        if (current is not null)
        {
            merged.Add(current);
        }

        return merged;
    }
}
