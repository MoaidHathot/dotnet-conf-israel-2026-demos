# 13 - Generic `Random` and `EqualityComparer<T>.Create` (.NET 11, bonus)

> Two small APIs that delete a surprising amount of code.

## The feature in one minute

- **`Random.NextInteger<T>()`**, `NextInteger<T>(T maxValue)`, `NextInteger<T>(T minValue, T maxValue)` for any `T : IBinaryInteger<T>, IMinMaxValue<T>` (`byte`, `long`, `Int128`, `UInt128`, ...).
- **`Random.NextBinaryFloat<T>()`** for any `T : IBinaryFloatingPointIeee754<T>` (`float`, `double`, `Half`, ...).
- Works great inside **generic math** code: one `Roll<T>()` for every integer type.
- **`EqualityComparer<T>.Create(keySelector, keyComparer?)`** builds a comparer from a key, optionally with a comparer for the key itself. (The `Create(equals, getHashCode)` overload has existed since .NET 8.)
- Gotcha: the key selector receives a **nullable** `T?`, so write `hobbit => hobbit?.Family` or you get CS8602.
- Pairs nicely with C# 15 collection expression arguments: `HashSet<Hobbit> families = [with(byFamily), ...]`.

## Links

- What's new in .NET 11 libraries: [Random generic methods](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/libraries#random-generic-methods), [EqualityComparer&lt;T&gt;.Create](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/libraries#equalitycomparertcreate)
- API docs: [Random.NextInteger](https://learn.microsoft.com/dotnet/api/system.random.nextinteger), [Random.NextBinaryFloat](https://learn.microsoft.com/dotnet/api/system.random.nextbinaryfloat), [EqualityComparer&lt;T&gt;.Create](https://learn.microsoft.com/dotnet/api/system.collections.generic.equalitycomparer-1.create)

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-01`, `01-01`, `01-02` | ~2 min |
| Full | Everything | ~4 min |

## Steps

### `00 - Random - 00 - before.cs`

**Shows:** `Next`, `NextInt64`, `NextSingle`, and casting for `byte` and `Half`.

**Output (random):** one table: `d20 │ 5`, `gold │ 512612`, `stones │ 222`, `luck │ 0.08913672`, `hope │ 0.333`.

### `00 - Random - 01 - generic.cs`

**Shows:** `NextInteger(1, 21)`, `NextInteger(0L, 1_000_000L)`, `NextInteger<byte>()`, `NextInteger<ulong>()`, `NextBinaryFloat<float>()`, `NextBinaryFloat<Half>()`.

**Say:** "`NextInt64()` stops at `long.MaxValue`, so a random `ulong` used to mean `NextBytes` plus `BitConverter`, or casting tricks. Now it's one generic call, for any integer type."

**Output (random):**

```text
         Anonymous Type
╭────────┬─────────────────────╮
│ Name   │ Value               │
├────────┼─────────────────────┤
│ d20    │ 15                  │
│ gold   │ 99617               │
│ stones │ 27                  │
│ stars  │ 7454379979815284879 │
│ luck   │ 0.18531352          │
│ hope   │ 0.434               │
╰────────┴─────────────────────╯
```

**Live-edit caution:** `NextInteger<UInt128>()` works too, but Dumpify 0.8.0 renders `Int128`/`UInt128` as `[No members]`. Print those with `Console.WriteLine` if you try it on stage.

### `00 - Random - 02 - generic math.cs`

**Shows:** `static T Roll<T>(T sides) where T : IBinaryInteger<T>, IMinMaxValue<T> => Random.Shared.NextInteger(T.One, sides + T.One);` used with `byte`, `int`, `long` and `ulong`.

**Say:** "Before .NET 11, this generic method needed a `switch` on `typeof(T)` or a pile of conversions."

**Output (random):** one table: `Byte │ 7`, `Int │ 17`, `Long │ 8`, `ULong │ 26`.

### `01 - EqualityComparer - 00 - before.cs`

**Shows:** A hand-written `IEqualityComparer<Hobbit>` class, and the .NET 8 `Create(equals, getHashCode)` overload.

**Output:** two identical `HashSet<Hobbit>` tables, labeled `comparer class` and `Create(equals, getHashCode)`:

```text
        HashSet<Hobbit>
╭───┬──────────┬──────────────╮
│ # │ Name     │ Family       │
├───┼──────────┼──────────────┤
│ 0 │ "Frodo"  │ "Baggins"    │
│ 1 │ "Sam"    │ "Gamgee"     │
│ 2 │ "Merry"  │ "Brandybuck" │
│ 3 │ "Pippin" │ "Took"       │
╰───┴──────────┴──────────────╯
        comparer class
```

**Point at:** Bilbo is missing: same family as Frodo, so the set kept the first Baggins.

### `01 - EqualityComparer - 01 - key selector.cs`

**Shows:** `EqualityComparer<Hobbit>.Create(hobbit => hobbit?.Family)`, used with `HashSet<T>`, `Distinct` and `Contains`.

**Output:** the same `HashSet<Hobbit>` table, then:

```text
       Anonymous Type
╭──────────────────┬───────╮
│ Name             │ Value │
├──────────────────┼───────┤
│ DistinctFamilies │ 4     │
│ BagginsAmongThem │ True  │
╰──────────────────┴───────╯
```

**Say:** "`DistinctBy` exists since .NET 6, but `HashSet`, `Dictionary`, `Contains`, `SequenceEqual` and friends all want an `IEqualityComparer<T>`. Now it's one line."

### `01 - EqualityComparer - 02 - collection expression.cs`

**Shows:** A key comparer (`StringComparer.OrdinalIgnoreCase`) on top of the key selector, passed into a collection expression with `with(byFamily)`.

**Output:** a `HashSet<Hobbit>` table with Frodo `"Baggins"`, Sam `"Gamgee"`, Merry `"Brandybuck"` and Pippin `"took"`. Bilbo `"BAGGINS"` and Peregrin `"Took"` are duplicates, ignoring case.
