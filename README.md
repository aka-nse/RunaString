<div align="center">
  <h1>RunaString</h1>
  <p>Abstraction of string manipulation</p>
</div>

----

RunaString is a library that provides a unified abstraction for Unicode text
buffers. It consistently handles UTF-16, UTF-8, and collections of Unicode
scalar values (`System.Text.Rune`) through common, strongly typed APIs.

The library is intended for low-allocation text processing, particularly in
use cases where text should be handled without repeatedly converting between
UTF-8 and UTF-16. It offers both owning types, backed by `Memory<T>`,
and allocation-free view types, backed by `Span<T>` or `ReadOnlySpan<T>`.

## How to Install

Sorry, this project is WIP.
No NuGet package is provided yet.

## Quick Start

### Creates string instance

```csharp
ImmutableArray<byte> source = [.."Hello, world!"u8];

// `From****` creates string instance with validation.
// The library guarantees Unicode validity and immutability for such instances.
var text1 = Utf8String.FromUtf8(source);

// `DangerousFrom****` creates string instance without validating.
// Although the users are responsible for Unicode validity and immutability of argument, it can avoid overheads.
var text2 = Utf8String.DangerousFromUtf8();

// UTF-8 string supports interpolation handler.
var text3 = Utf8String.FromFormat($"Hello, {username}!");

// Every string type has `FromRunes`/`FromString` to convert encoding.
// These builders always allocate internal buffer.
var text4 = Utf8String.FromRunes([(Rune)'f', (Rune)'o', (Rune)'o']);
var text5 = Utf8String.FromString("bar");

// Memory-based strings can be converted into span-based strings.
Utf8SpanString reftext = text1;
```

### Rune-base index manipulations

Although first time to obtain the index instance who points specified position
are O(n) overhead, easy way to access second or more with O(1) are provided.

```csharp
var text = Utf8String.FromUtf8(source);

// `IncrementBegin`/`DecrementEnd` always can be obtained with O(1).
Utf8Index begin = text.IncrementBegin;

// `IncrementEnd()`/`DecrementBegin()` takes O(n) overheads.
Utf8Index end = text.IncrementEnd();

// `GetIndexByRuneIndex` gets index instance for any position with O(n).
Utf8Index someIndex1 = text.GetIndexByRuneIndex(3);
Utf8Index someIndex2 = text.GetIndexByRuneIndex(5);

// following APIs are O(1).
Rune someRune1 = text[someIndex1];
text.TryGetRune(someIndex2, out Rune someRune2, out int codeUnitConsumed);
Utf8String partOfText = text.Slice(RunaRange.Create(someRune1, someRune2));
```

## Concepts and Restrictions

- RunaString supports .NET 10 and later. It is not compatible with .NET
  Standard or .NET Framework.

- Text positions are represented by encoding-specific index types. Each index
  contains both a rune index and a code-unit index, such as a UTF-16 character
  or UTF-8 byte index. `RunaIndexMappedString` can be used to build a rune index
  mapping for efficient random access.

- UTF-8 and UTF-16 text types require valid encoded sequences. The checked
  factory methods validate sequences on creation. If the caller guarantees
  validity and validation would be unnecessary, the `DangerousFrom*` APIs
  can be used instead.

- Operations are performed primarily in units of Unicode scalar values
  (`System.Text.Rune`). RunaString does not provide grapheme-cluster-based
  APIs. Combining characters and other sequences of multiple runes are therefore
  handled as separate scalar values.

- When an instance is created from an external memory buffer or span, it
  behaves as a view of that sequence. When text is generated from runes or
  another encoding, RunaString allocates an internal buffer to hold the result.

- Comparisons and searches are based on ordinal values. RunaString does not
  provide locale-sensitive, culture-aware, or normalization-aware comparison
  operations.

## Basic APIs

This library provides two conceptual APIs *string* and *index*. Furthermore
*string* types are classified `ReadOnlyMemory<T>` base and `ReadOnlySpan<T>`.

|              | memory-based string | span-based string | index        |
|:------------:|:--------------------|:------------------|:-------------|
| UTF-8        | `Utf8String`        | `Utf8SpanString`  | `Utf8Index`  |
| UTF-16(char) | `CharsString`       | `CharsSpanString` | `CharsIndex` |
| UTF-32(Rune) | `RunesString`       | `RunesSpanString` | `RunesIndex` |

### index

Index types are based on the interface system shown below.

```mermaid
classDiagram
    class IRunaIndex { <<interface>>
        + RuneIndex: int
        + CodeUnitIndex: int
    }
    class IRunaIndex_TSelf["IRunaIndex&lt;TSelf&gt;"] { <<interface>> }
    IRunaIndex <|-- IRunaIndex_TSelf

    IRunaIndex_TSelf <|.. Utf8Index
    IRunaIndex_TSelf <|.. CharsIndex
    IRunaIndex_TSelf <|.. RunesIndex
```

Index types expose two int property: `RuneIndex` and `CodeUnitIndex`. This
enables scalar-value-based random access. Instead, each index instance points to
a character position that is valid only with respect to the string instance from
which it was derived.

### strings

String types are based on the interface system shown below.

```mermaid
classDiagram
    class IRunaEnumerable~TSelf, TEnumerator~ { <<interface>> }
    class IRunaStringBase~TSelf, TIndex~ { <<interface>> }
    class IRunaStringViewable~TSelf, TView, TIndex~ { <<interface>> }
    class IRunaString~TSelf, TView, TEnumerator, TIndex~ { <<interface>> }

    IRunaStringBase~TSelf, TIndex~ <|-- IRunaStringViewable~TSelf, TView, TIndex~
    IRunaEnumerable~TSelf, TEnumerator~ <|-- IRunaString~TSelf, TView, TEnumerator, TIndex~
    IRunaStringViewable~TSelf, TView, TIndex~ <|-- IRunaString~TSelf, TView, TEnumerator, TIndex~

    IRunaString~TSelf, TView, TIndex~ <|.. Utf8String
    IRunaString~TSelf, TView, TIndex~ <|.. Utf8SpanString
    Utf8String ..> Utf8SpanString: convert

    IRunaString~TSelf, TView, TIndex~ <|.. CharsString
    IRunaString~TSelf, TView, TIndex~ <|.. CharsSpanString
    CharsString ..> CharsSpanString: convert

    IRunaString~TSelf, TView, TIndex~ <|.. RunesString
    IRunaString~TSelf, TView, TIndex~ <|.. RunesSpanString
    RunesString ..> RunesSpanString: convert
```

Memory-based strings can be manipulated without being subject to `ref struct`
constraints. By contrast, Span-based strings are `ref struct` types, but they
impose no restrictions on the form of the underlying buffer. Memory-based
strings always can be converted into Span-based strings.

## License

This library is provided under [Apache License v2](./LICENSE.txt).
