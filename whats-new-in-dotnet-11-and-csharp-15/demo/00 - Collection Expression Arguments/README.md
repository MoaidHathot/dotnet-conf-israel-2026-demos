# 00 - Collection Expression Arguments (C# 15)

> C# 12 gave us `[1, 2, 3]`. C# 15 lets the collection expression talk to the constructor: `[with(...), 1, 2, 3]`.

## The feature in one minute

- A `with(...)` element, which **must be the first element**, passes arguments to whatever creates the collection:
  - the **constructor** of a class/struct that implements `IEnumerable` (`List<T>`, `HashSet<T>`, `Dictionary<K,V>`, your own types),
  - or the **`Create` method** of a `[CollectionBuilder]` type: the arguments go *before* the `ReadOnlySpan<T>` parameter.
- Normal overload resolution picks the constructor/`Create` overload: positional and named arguments, optional parameters and `params` all work.
- Interfaces:

  | Target type | Allowed `with(...)` |
  | --- | --- |
  | `IEnumerable<T>`, `IReadOnlyCollection<T>`, `IReadOnlyList<T>` | `with()` (empty) only |
  | `ICollection<T>`, `IList<T>` | `with()`, `with(int capacity)`, creates a `List<T>` |

- **Not supported:** arrays, `Span<T>`, `ReadOnlySpan<T>` (CS9355).
- Arguments are evaluated first, left to right, exactly once.
- `with(...)` arguments are **ignored** when the compiler picks the *target type* (overload resolution, generic inference), so they can't disambiguate `Print(List<T>)` vs `Print(HashSet<T>)` (CS0121).
- New capability: a type **without a parameterless constructor** can now be a collection expression target, as long as you use `with(...)`.
- Not in C# 15: dictionary expressions (`["Frodo": 50]`). The `with(...)` design was actually motivated by them (comparers for dictionaries and sets).

## Links

- What's new in C# 15: [Collection expression arguments](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15#collection-expression-arguments)
- Language reference: [Collection expression arguments](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions#collection-expression-arguments)
- Language reference: [Collection builder](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions#collection-builder)
- Feature specification: [Collection expression arguments](https://learn.microsoft.com/dotnet/csharp/language-reference/proposals/csharp-15.0/collection-expression-arguments)
- Champion issue: [dotnet/csharplang#8887](https://github.com/dotnet/csharplang/issues/8887)
- My .NET Conf Israel 2023 collection expressions demos (C# 12): [whats-new-in-c#-12/demo/02 - Collection Expressions](https://github.com/MoaidHathot/dotnet-conf-israel-2023/tree/main/whats-new-in-c%23-12/demo/02%20-%20Collection%20Expressions)

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `01-00`, `01-01`, `02-00`, `02-01`, `05-00`, `05-01` | ~4 min |
| Medium | Short + `00-00`, `03-00`, `04-00`, `06-01` | ~7 min |
| Full | Everything | ~11 min |

## Run

```powershell
cd "00 - Collection Expression Arguments"
dotnet run "01 - HashSet - 01 - with comparer.cs"
```

## Steps

### `00 - Recap - 00.cs`

**Shows:** C# 12 collection expressions: arrays, `List<T>`, `HashSet<T>`, `IEnumerable<T>`, spread (`..`) and `[]`.

**Say:** "Quick recap from 2023: one syntax for every collection type, the compiler picks the best way to build it. People loved it. And the very first complaint was: *how do I pass a comparer? a capacity?*"

**Output:** four tables headed `string[4]`, `List<string>`, `HashSet<string>` and, for `IEnumerable<string> nazgulFriends = []`, `string[0]`.

**Point at:** the last header. For an empty `IEnumerable<string>` the compiler simply used an empty array.

### `01 - HashSet - 00 - before.cs`

**Shows:** The problem. A `HashSet<string>` built with a collection expression is case-sensitive (5 wizards). The two workarounds: a collection *initializer* (`new(...) { ... }`) or wrapping the collection expression in a constructor call.

**Say:** "Both workarounds work, but the first throws away the collection expression syntax, and the second builds a temporary collection only to copy it into the set."

**Output:** three `HashSet<string>` tables, labeled `expression` (5 wizards: `"Gandalf"`, `"GANDALF"`, `"gandalf"`, `"Saruman"`, `"Radagast"`), `initializer` (3) and `constructor` (3).

### `01 - HashSet - 01 - with comparer.cs`

**Shows:** `[with(StringComparer.OrdinalIgnoreCase), ...]`.

**Say:** "`with` must be the first element. Its arguments go to the `HashSet<T>` constructor. Read it as: *a hash set, with this comparer, of these elements*."

**Output:**

```text
╭───┬─────────────────╮
│ # │ HashSet<string> │
├───┼─────────────────┤
│ 0 │ "Gandalf"       │
│ 1 │ "Saruman"       │
│ 2 │ "Radagast"      │
╰───┴─────────────────╯
```

### `02 - List - 00 - capacity before.cs`

**Shows:** `List<T>` capacity growth as members join, collected into `Snapshot` records and dumped as one table: `4 -> 8 -> 16`, so the backing array is reallocated twice.

**Say:** "Every time we cross the capacity, the list allocates a bigger array and copies everything. When I *know* the fellowship has nine walkers, I want to say so up front."

**Output:**

```text
     List<Snapshot>
╭───┬───────┬──────────╮
│ # │ Count │ Capacity │
├───┼───────┼──────────┤
│ 0 │ 4     │ 4        │
│ 1 │ 5     │ 8        │
│ 2 │ 6     │ 8        │
│ 3 │ 7     │ 8        │
│ 4 │ 8     │ 8        │
│ 5 │ 9     │ 16       │
╰───┴───────┴──────────╯
```

### `02 - List - 01 - with capacity.cs`

**Shows:** `[with(capacity: hobbits.Length + companions.Length), .. hobbits]`, a named argument, combined with a spread. The `Capacity` column stays `9` in every row: no reallocations.

**Say:** "Named arguments work, because this is plain overload resolution against the constructor."

### `02 - List - 02 - constructor overloads.cs`

**Shows:** `with()`, `with(32)`, `with(capacity: 32)`, `with(hobbits)` (the `List<T>(IEnumerable<T>)` constructor!) and `with(collection: hobbits)` plus more elements.

**Say:** "`with(hobbits)` doesn't *add* an element, it calls the copy constructor, and then the remaining elements are added. It's whatever the constructor does."

**Output:**

```text
                                  ListInfo[5]
╭───┬──────┬───────┬──────────┬────────────────────────────────────────────────╮
│ # │ Name │ Count │ Capacity │ Items                                          │
├───┼──────┼───────┼──────────┼────────────────────────────────────────────────┤
│ 0 │ "a"  │ 1     │ 4        │ "Gandalf"                                      │
│ 1 │ "b"  │ 1     │ 32       │ "Gandalf"                                      │
│ 2 │ "c"  │ 1     │ 32       │ "Gandalf"                                      │
│ 3 │ "d"  │ 5     │ 8        │ "Frodo, Sam, Merry, Pippin, Gandalf"           │
│ 4 │ "e"  │ 9     │ 16       │ "Frodo, Sam, Merry, Pippin, Gandalf, Frodo,    │
│   │      │       │          │ Sam, Merry, Pippin"                            │
╰───┴──────┴───────┴──────────┴────────────────────────────────────────────────╯
```

### `03 - Dictionary - 00 - comparer.cs`

**Shows:** `Dictionary<string, int> ages = [with(StringComparer.OrdinalIgnoreCase)];` and `with(capacity: 100, comparer: ...)`.

**Say:** "Case-insensitive dictionaries were *the* motivating scenario for this feature. Notice the capacity: 107. The dictionary rounds up to a prime."

**Output:** two small tables: `FRODO │ 50`, `bilbo │ 111` (case-insensitive lookups), then `frodo │ "Bag End"`, `Capacity │ 107`.

### `03 - Dictionary - 01 - elements.cs`

**Shows:** Adding key/value elements to a `Dictionary` via a collection expression, `[with(comparer), new("Frodo", 50), new("Bilbo", 111)]`.

**Say:** "Remember the 2023 demo, where I needed an `Add(KeyValuePair)` extension method to put pairs in a dictionary? Still needed, because `Dictionary` implements that `Add` explicitly. But now it's a C# 14 extension block, and now I can pass the comparer. Dictionary expressions, `["Frodo": 50]`, are still in design and not part of C# 15."

### `04 - Interfaces - 00.cs`

**Shows:** `IList<T>`/`ICollection<T>` accept `with(capacity: ...)` and are backed by `List<T>`; `IReadOnlyList<T>` only accepts an empty `with()` and is backed by a compiler-synthesized read-only type. Each dump's **header** is the runtime type, its **label** the declared interface.

**Output (last table):**

```text
╭───┬────────────────────────────╮
│ # │ <>z__ReadOnlyArray<string> │
├───┼────────────────────────────┤
│ 0 │ "Gandalf"                  │
│ 1 │ "Saruman"                  │
╰───┴────────────────────────────╯
      IReadOnlyList<string>
```

The first two tables are headed `List<string>`, labeled `IList<string>` and `ICollection<string>`.

### `05 - Custom - 00 - no parameterless ctor - error.cs` (does not compile)

**Shows:** A `Fellowship(string name) : List<string>` type that has no parameterless constructor.

**Expect:** `CS9214: Collection expression type must have an applicable constructor that can be called with no arguments.`

**Say:** "Before C# 15 this type could never be a collection expression target."

### `05 - Custom - 01 - with.cs`

**Shows:** `[with("The Fellowship of the Ring"), "Frodo", "Sam", "Gandalf"]`, so the required constructor argument comes from `with`.

**Output:** a `Fellowship` table with `"Frodo"`, `"Sam"`, `"Gandalf"`, labeled `The Fellowship of the Ring` (the name came from `with`).

### `06 - CollectionBuilder - 00 - CSharp 12.cs`

**Shows:** The 2023 `[CollectionBuilder]` demo (fellowship + builder with `Create(ReadOnlySpan<string>)`), written as a file-based app.

**Say:** "This is the exact pattern from 2023, `ImmutableArray<T>` works the same way. The builder only receives the elements, so where does the name come from? It's hard-coded."

**Output:** a `Fellowship` table with the 9 members, labeled `The Fellowship of the Ring`.

### `06 - CollectionBuilder - 01 - with arguments.cs`

**Shows:** A second `Create(string name, ReadOnlySpan<string> members)` overload, and `[with("Thorin and Company"), "Bilbo Baggins", ...]`.

**Say:** "For builder types, `with` arguments go *before* the span parameter. The span is always last. Overload resolution picks the `Create` method, so you can offer several."

**Output:** two `Fellowship` tables: 9 members labeled `The Fellowship of the Ring`, and 7 members labeled `Thorin and Company`.

### `07 - Restrictions - 00 - error.cs` (does not compile)

**Expect:**

```text
CS9357: 'with(...)' element for a read-only interface must be empty if present   <- IEnumerable<T> with capacity
CS9355: 'with(...)' elements are not supported for type 'string[]'
CS9355: 'with(...)' elements are not supported for type 'Span<string>'
CS9354: 'with(...)' element must be the first element
CS0121: The call is ambiguous between ... List<int>.List(IEnumerable<int>) and List<int>.List(int)   <- with(default)
```

### `07 - Restrictions - 01 - overload resolution - error.cs` (does not compile)

**Shows:** `Council.Summon(List<string>)` and `Council.Summon(HashSet<string>)`, called with `[with(StringComparer.OrdinalIgnoreCase), ...]`.

**Expect:** `CS0121: The call is ambiguous between 'Council.Summon(List<string>)' and 'Council.Summon(HashSet<string>)'`

**Say:** "Only `HashSet` has a constructor that takes a comparer, but the compiler deliberately ignores `with` arguments when it picks the target type. Same rule as target-typed `new(...)`."

### `07 - Restrictions - 02 - overload resolution - fixed.cs`

**Shows:** Fix it with a typed variable, or a cast: `(HashSet<string>)[with(...), ...]`.

**Output:** `HashSet: 2 members` (twice)

## Q&A prep

- **Does `with` allocate anything extra?** No. It's the same constructor/`Create` call you'd write by hand, followed by the normal collection expression lowering.
- **Can I use it with immutable collections?** Yes, verified on SDK 11.0.101: `ImmutableHashSet<string> set = [with(StringComparer.OrdinalIgnoreCase), ...]`, `ImmutableSortedSet<T>` and `ImmutableDictionary<K,V>` all work, because their builders expose `Create(comparer, ReadOnlySpan<T>)` overloads.
- **Breaking change?** `with(...)` used to parse as a call to a method named `with`. It's only reinterpreted with `LangVersion` 15+, and `@with(...)` still calls such a method.
- **`dynamic` arguments?** Not allowed.
