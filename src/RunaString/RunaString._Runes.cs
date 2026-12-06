using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace RunaString;

partial class RunaString
{
    extension(ReadOnlySpan<Rune> source)
    {
        /// <summary>
        /// Creates a <see cref="RunesSpanString"/> from the given read-only span of <see cref="Rune"/>.
        /// </summary>
        /// <returns></returns>
        public RunesSpanString AsRunaString() => new(source);
    }

    extension(ReadOnlyMemory<Rune> source)
    {
        /// <summary>
        /// Creates a <see cref="RunesString"/> from the given read-only span of <see cref="Rune"/>.
        /// </summary>
        /// <returns></returns>
        public RunesString AsRunaString() => new(source);
    }
}


/// <summary>
/// Represents an enumerable collection of Unicode runes backed by a read-only memory of <see cref="Rune"/>.
/// </summary>
/// <param name="source"></param>
[RunaString]
public readonly partial struct RunesString(ReadOnlyMemory<Rune> source)
    : IRunaString<RunesString, RunesSpanString, RunesMemoryEnumerator, RunesIndex>
{
    #region base members

    /// <summary>
    /// Gets the source data as a read-only span of characters, which serves as the underlying buffer for enumerating Unicode runes in this enumerable.
    /// </summary>
    public ReadOnlyMemory<Rune> Source { get; } = source;

    /// <inheritdoc />
    public override string ToString()
    {
        var len = 0;
        foreach (var rune in Source.Span)
        {
            len += rune.Utf16SequenceLength;
        }
        return string.Create(len, Source.Span, static (span, source) =>
        {
            foreach (var rune in source)
            {
                span = span.Slice(rune.EncodeToUtf16(span));
            }
        });
    }

    /// <inheritdoc />
    public override int GetHashCode() =>
        RuneHelpers.GetHashCode(Source.Span);

    #region source generated members

    public partial Rune this[RunesIndex index] { get; }
    public partial bool TryGetRune(RunesIndex index, out Rune rune);

    #endregion

    #endregion

    #region creation

    /// <inheritdoc />
    public static RunesString FromRunes(scoped ReadOnlySpan<Rune> runes) =>
        new(runes.ToArray());

    /// <inheritdoc />
    public static RunesString FromString(scoped ReadOnlySpan<char> str)
    {
        var runes = new Rune[CharHelpers.GetRuneCount(str)];
        var count = 0;
        foreach (var rune in str.EnumerateRunes())
        {
            runes[count++] = rune;
        }
        return new(runes);
    }

    #endregion

    #region slicing

    /// <inheritdoc />
    public RunesString Slice(Index runeStart) =>
        new(Source.Slice(runeStart.GetOffset(GetRuneCount())));

    /// <inheritdoc />
    public RunesString Slice(Range runeRange)
    {
        var runeStart = runeRange.Start.GetOffset(GetRuneCount());
        var runeLength = runeRange.End.GetOffset(GetRuneCount()) - runeStart;
        return new(Source.Slice(runeStart, runeLength));
    }

    /// <inheritdoc />
    public RunesString Slice(RunesIndex start) =>
        new(Source.Slice(start.RuneIndex));

    /// <inheritdoc />
    public RunesString Slice(RunaRange<RunesIndex> range) =>
        new(Source.Slice(range.Start.RuneIndex, range.End.RuneIndex - range.Start.RuneIndex));

    #endregion

    #region enumerations

    /// <inheritdoc />
    public RunesIndex Increment(ref RunesIndex index) =>
        ((RunesSpanString)this).Increment(ref index);

    /// <inheritdoc />
    public RunesIndex IncrementBegin =>
        ((RunesSpanString)this).IncrementBegin;

    /// <inheritdoc />
    public RunesIndex GetIncrementEnd() =>
        ((RunesSpanString)this).GetIncrementEnd();

    /// <inheritdoc />
    public RunesIndex Decrement(ref RunesIndex index) =>
        ((RunesSpanString)this).Decrement(ref index);

    /// <inheritdoc />
    public RunesIndex DecrementEnd =>
        ((RunesSpanString)this).DecrementEnd;

    /// <inheritdoc />
    public RunesIndex GetDecrementBegin() =>
        ((RunesSpanString)this).GetDecrementBegin();

    /// <inheritdoc />
    public RunesMemoryEnumerator GetEnumerator() =>
        RunesMemoryEnumerator.Create(Source);

    #endregion

    #region rune-base manipulations

    /// <inheritdoc />
    public bool TryGetRune(RunesIndex index, out Rune rune, out int codeUnitConsumed) =>
        ((RunesSpanString)this).TryGetRune(index, out rune, out codeUnitConsumed);

    /// <inheritdoc />
    public RunesIndex GetIndexByRuneIndex(int runeIndex) =>
        new(runeIndex);

    /// <inheritdoc />
    public bool IsInRange(RunesIndex index) =>
        ((RunesSpanString)this).IsInRange(index);

    /// <inheritdoc />
    public int GetRuneCount() =>
        Source.Length;

    #endregion

    #region comparison and equality

    /// <inheritdoc />
    public int CodeUnitIndexOf(RunesSpanString pattern) =>
        ((RunesSpanString)this).CodeUnitIndexOf(pattern);

    /// <inheritdoc />
    public bool StartsWith(RunesSpanString pattern) =>
        ((RunesSpanString)this).StartsWith(pattern);

    /// <inheritdoc />
    public bool EndsWith(RunesSpanString pattern) =>
        ((RunesSpanString)this).EndsWith(pattern);

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj) =>
        obj is Utf8String other && Equals(this, other);

    /// <inheritdoc />
    public int CompareTo(RunesString other) => Compare(this, other);

    /// <inheritdoc />
    public bool Equals(RunesString other) => Equals(this, other);

    /// <inheritdoc />
    public static bool Equals(RunesString x, RunesString y) =>
        RunesSpanString.Equals(x, y);

    /// <inheritdoc />
    public static bool Equals(RunesString x, RunesSpanString y) =>
        RunesSpanString.Equals(x, y);

    /// <inheritdoc />
    public static bool Equals(RunesSpanString x, RunesString y) =>
        RunesSpanString.Equals(x, y);

    /// <inheritdoc />
    public static int Compare(RunesString x, RunesString y) =>
        RunesSpanString.Compare(x, y);

    /// <inheritdoc />
    public static int Compare(RunesString x, RunesSpanString y) =>
        RunesSpanString.Compare(x, y);

    /// <inheritdoc />
    public static int Compare(RunesSpanString x, RunesString y) =>
        RunesSpanString.Compare(x, y);

    /// <inheritdoc />
    public static bool operator ==(RunesString x, RunesString y) =>
        Equals(x, y);

    /// <inheritdoc />
    public static bool operator ==(RunesString x, RunesSpanString y) =>
        Equals(x, y);

    /// <inheritdoc />
    public static bool operator ==(RunesSpanString x, RunesString y) =>
        Equals(x, y);

    /// <inheritdoc />
    public static bool operator !=(RunesString x, RunesString y) =>
        !Equals(x, y);

    /// <inheritdoc />
    public static bool operator !=(RunesString x, RunesSpanString y) =>
        !Equals(x, y);

    /// <inheritdoc />
    public static bool operator !=(RunesSpanString x, RunesString y) =>
        !Equals(x, y);

    #endregion

    #region type conversion

    /// <inheritdoc />
    public RunesSpanString AsView() => new(Source.Span);

    #endregion
}


/// <summary>
/// Represents an enumerable collection of Unicode runes backed by a read-only span of <see cref="Rune"/>.
/// </summary>
/// <param name="source"></param>
[RunaString]
public readonly ref partial struct RunesSpanString(ReadOnlySpan<Rune> source)
    : IRunaString<RunesSpanString, RunesSpanString, RunesSpanEnumerator, RunesIndex>
{
    #region base members

    /// <summary>
    /// Gets the source data as a read-only span of characters, which serves as the underlying buffer for enumerating Unicode runes in this enumerable.
    /// </summary>
    public ReadOnlySpan<Rune> Source { get; } = source;

    /// <inheritdoc />
    public override string ToString()
    {
        var len = 0;
        foreach (var rune in Source)
        {
            len += rune.Utf16SequenceLength;
        }
        return string.Create(len, Source, static (span, source) =>
        {
            foreach (var rune in source)
            {
                span = span.Slice(rune.EncodeToUtf16(span));
            }
        });
    }

    /// <inheritdoc />
    public override int GetHashCode() => RuneHelpers.GetHashCode(Source);

    #region source generated members

    public partial Rune this[RunesIndex index] { get; }
    public partial bool TryGetRune(RunesIndex index, out Rune rune);

    #endregion

    #endregion

    #region creation

    /// <inheritdoc />
    public static RunesSpanString FromRunes(scoped ReadOnlySpan<Rune> runes) =>
        RunesString.FromRunes(runes);

    /// <inheritdoc />
    public static RunesSpanString FromString(scoped ReadOnlySpan<char> str) =>
        RunesString.FromString(str);

    #endregion

    #region slicing

    /// <inheritdoc />
    public RunesSpanString Slice(Index runeStart) =>
        new(Source.Slice(runeStart.GetOffset(GetRuneCount())));

    /// <inheritdoc />
    public RunesSpanString Slice(Range runeRange)
    {
        var runeStart = runeRange.Start.GetOffset(GetRuneCount());
        var runeLength = runeRange.End.GetOffset(GetRuneCount()) - runeStart;
        return new(Source.Slice(runeStart, runeLength));
    }

    /// <inheritdoc />
    public RunesSpanString Slice(RunesIndex start) =>
        new(Source.Slice(start.RuneIndex));

    /// <inheritdoc />
    public RunesSpanString Slice(RunaRange<RunesIndex> range) =>
        new(Source.Slice(range.Start.RuneIndex, range.End.RuneIndex - range.Start.RuneIndex));

    #endregion

    #region enumerations

    /// <inheritdoc />
    public RunesIndex Increment(ref RunesIndex index)
    {
        var newIndex = index.RuneIndex + 1;
        if (Source.Length < newIndex)
        {
            return index;
        }
        return index = new(newIndex);
    }

    /// <inheritdoc />
    public RunesIndex IncrementBegin => RunesIndex.IncrementBegin;

    /// <inheritdoc />
    public RunesIndex GetIncrementEnd() => new(Source.Length);

    /// <inheritdoc />
    public RunesIndex Decrement(ref RunesIndex index)
    {
        if ((uint)index.RuneIndex <= 0)
        {
            return index = RunesIndex.DecrementEnd;
        }
        return index = new(index.RuneIndex - 1);
    }

    /// <inheritdoc />
    public RunesIndex DecrementEnd => RunesIndex.DecrementEnd;

    /// <inheritdoc />
    public RunesIndex GetDecrementBegin() => new(Source.Length - 1);

    /// <inheritdoc />
    public RunesSpanEnumerator GetEnumerator() =>
        RunesSpanEnumerator.Create(Source);

    #endregion

    #region rune-base manipulations

    /// <inheritdoc />
    public bool TryGetRune(RunesIndex index, out Rune rune, out int codeUnitConsumed)
    {
        if ((uint)index.RuneIndex >= (uint)Source.Length)
        {
            rune = default;
            codeUnitConsumed = 0;
            return false;
        }
        rune = Source[index.RuneIndex];
        codeUnitConsumed = 1;
        return true;
    }

    /// <inheritdoc />
    public RunesIndex GetIndexByRuneIndex(int runeIndex) => new(runeIndex);

    /// <inheritdoc />
    public bool IsInRange(RunesIndex index) =>
        (uint)index.RuneIndex < (uint)Source.Length;

    /// <inheritdoc />
    public int GetRuneCount() => Source.Length;

    #endregion

    #region comparison and equality

    /// <inheritdoc />
    public int CodeUnitIndexOf(scoped RunesSpanString pattern) =>
        MemoryExtensions.IndexOf(Source, pattern.Source);

    /// <inheritdoc />
    public bool StartsWith(scoped RunesSpanString pattern) =>
        MemoryExtensions.StartsWith(Source, pattern.Source);

    /// <inheritdoc />
    public bool EndsWith(scoped RunesSpanString pattern) =>
        MemoryExtensions.EndsWith(Source, pattern.Source);

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj) => false;

    /// <inheritdoc />
    public int CompareTo(scoped RunesSpanString other) => Compare(this, other);

    /// <inheritdoc />
    public bool Equals(scoped RunesSpanString other) => Equals(this, other);

    /// <inheritdoc />
    public static bool Equals(scoped RunesSpanString x, scoped RunesSpanString y) =>
        InternalHelpers.Equals(x.Source, y.Source);

    /// <inheritdoc />
    public static int Compare(scoped RunesSpanString x, scoped RunesSpanString y) =>
        InternalHelpers.Compare<RunesSpanString, RunesSpanEnumerator>(x, y);

    /// <inheritdoc />
    public static bool operator ==(scoped RunesSpanString x, scoped RunesSpanString y) => Equals(x, y);

    /// <inheritdoc />
    public static bool operator !=(scoped RunesSpanString x, scoped RunesSpanString y) => !Equals(x, y);

    #endregion

    #region conversion

    /// <inheritdoc />
    public RunesSpanString AsView() => this;

    /// <summary>
    /// Defines an implicit conversion from <see cref="RunesString" /> to <see cref="RunesSpanString" /> that creates a new <see cref="RunesSpanString" /> representing the UTF-8 encoded string.
    /// </summary>
    /// <param name="str"></param>
    public static implicit operator RunesSpanString(RunesString str) =>
        new(str.Source.Span);

    #endregion
}
