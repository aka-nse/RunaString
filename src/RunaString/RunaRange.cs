namespace RunaString;

/// <summary>
/// Represents a range which ranged by two <typeparamref name="TIndex"/> instances.
/// </summary>
/// <typeparam name="TIndex"></typeparam>
/// <param name="Start"></param>
/// <param name="End"></param>
public record struct RunaRange<TIndex>(TIndex Start, TIndex End)
    : IEquatable<RunaRange<TIndex>>
    where TIndex : IRunaIndex<TIndex>
{
}


/// <summary>
/// Provides factory methods for creating ranges.
/// </summary>
public static class RunaRange
{
    /// <summary>
    /// Creates a range between the specified start and end indexes.
    /// </summary>
    /// <typeparam name="TIndex">The type of the start and end indexes.</typeparam>
    /// <param name="start">The inclusive start index of the range.</param>
    /// <param name="end">The inclusive end index of the range.</param>
    /// <returns>A range containing the specified start and end indexes.</returns>
    public static RunaRange<TIndex> Create<TIndex>(TIndex start, TIndex end)
        where TIndex : IRunaIndex<TIndex>
        => new(start, end);
}