# 01 - Extension Indexers (C# 15)

> C# 14 gave us extension *everything*: properties, static members, operators... except indexers. C# 15 closes the gap.

## The feature in one minute

- Declared inside a C# 14 `extension(...)` block: `extension<T>(IEnumerable<T> source) { public T this[int index] => ...; }`
- Indexers are instance members, so the extension block **must name its receiver**.
- Anything an ordinary indexer can do: any parameter types, multiple parameters, named arguments at the call site, getters and setters, `ref` receivers for value types.
- **Lookup order** (LDM 2026-03-09): real instance indexers, then implicit instance `Index`/`Range` support, then extension indexers, then implicit extension support. An extension can never hijack an existing instance indexer.
- Extensions participate in **implicit `Index`/`Range` support** and **list patterns**: add an extension `Count`/`Length` (plus `Slice`) and you get `source[^1]`, `source[1..5]` and `source is [var first, .., var last]` for free.
- Never considered for `string` and arrays (their indexers are special in the spec), and never on `base`.
- Under the hood: compiled to static `get_Item`/`set_Item` implementation methods; `[IndexerName]` is supported; can't be used in expression trees.

## Links

- What's new in C# 15: [Extension indexers](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15#extension-indexers)
- Language reference: [Extension declaration, extension indexers](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/extension#extension-indexers)
- Feature specification: [Extension indexers](https://learn.microsoft.com/dotnet/csharp/language-reference/proposals/csharp-15.0/extension-indexers)
- Champion issue: [dotnet/csharplang#9856](https://github.com/dotnet/csharplang/issues/9856)
- Design notes: [LDM 2026-03-09, extension indexers](https://github.com/dotnet/csharplang/blob/main/meetings/2026/LDM-2026-03-09.md#extension-indexers)
- Background: [C# 14 extension members](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14#extension-members)

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `01-00`, `02-00`, `02-02`, `02-03` | ~3 min |
| Medium | Short + `00-00`, `02-04`, `03-00`, `03-01` | ~6 min |
| Full | Everything | ~9 min |

## Run

```powershell
cd "01 - Extension Indexers"
dotnet run "02 - Indexer - 00.cs"
```

## Steps

### `00 - Recap - 00 - CSharp 14 extension members.cs`

**Shows:** A C# 14 `extension(IEnumerable<string> members)` block with an extension **property** (`IsEmpty`), an extension method, and a **static** extension property (`IEnumerable<string>.Walkers`).

**Say:** "Last year's big feature. A whole block of members for a receiver type, not just methods. One thing was missing from the list."

**Output:**

```text
               Anonymous Type
╭──────────────────────┬───────────────────╮
│ Name                 │ Value             │
├──────────────────────┼───────────────────┤
│ FellowshipIsEmpty    │ False             │
│ NazgulFriendsIsEmpty │ True              │
│ Hobbits              │ ╭───┬───────────╮ │
│                      │ │ # │ string[4] │ │
│                      │ ├───┼───────────┤ │
│                      │ │ 0 │ "Frodo"   │ │
│                      │ │ 1 │ "Sam"     │ │
│                      │ │ 2 │ "Merry"   │ │
│                      │ │ 3 │ "Pippin"  │ │
│                      │ ╰───┴───────────╯ │
│ Walkers              │ 9                 │
╰──────────────────────┴───────────────────╯
```

### `01 - Before - 00 - error.cs` (does not compile)

**Shows:** `fellowship[2]` on an `IEnumerable<string>`.

**Expect:** `CS0021: Cannot apply indexing with [] to an expression of type 'IEnumerable<string>'`

### `01 - Before - 01 - ElementAt.cs`

**Shows:** The workarounds: `ElementAt(2)` or a classic `At(2)` extension method.

**Say:** "We could always add methods. We could never add an indexer."

### `02 - Indexer - 00.cs`

**Shows:** `extension<T>(IEnumerable<T> source) { public T this[int index] => source.ElementAt(index); }`, and now `fellowship[2]` compiles.

**Say:** "Same block syntax as C# 14. The receiver must have a name, `source`, because an indexer is always an instance member."

**Output:** `"Sam"` (Dumpify quotes strings, so you can see there's no stray whitespace)

### `02 - Indexer - 01 - hat - error.cs` (does not compile)

**Shows:** `fellowship[^1]` with only a `this[int]` extension.

**Expect:** `CS0021: Cannot apply indexing with [] to an expression of type 'IEnumerable<string>'`

**Say:** "The compiler doesn't know how to count from the end, because there's no `Count`."

### `02 - Indexer - 02 - Count.cs`

**Shows:** Add an extension **property** `Count`. Now `fellowship[^1]` works, without ever writing an `Index` indexer.

**Say:** "This is the implicit index support from C# 8, and the language design team decided extension members participate in it."

**Output:** `"Sam"`, `"Boromir"`

### `02 - Indexer - 03 - Slice.cs`

**Shows:** Add an extension `Slice(int start, int length)`. Now `fellowship[1..5]` works too.

**Output:** `"Sam"`, `"Boromir"`, and a table with `"Frodo"`, `"Sam"`, `"Merry"`, `"Pippin"`, headed `IListSkipTakeIterator<string>`.

**Point at:** the header. It's the type our `Slice` returned, `Skip(...).Take(...)`, so the slice is lazy.

### `02 - Indexer - 04 - list patterns.cs`

**Shows:** List patterns on an `IEnumerable<T>`: `fellowship is [var guide, "Frodo", .. var others, var last]` and a `switch` with `[]`, `[var alone]`, `["Gandalf", ..]`.

**Say:** "List patterns need a count, an indexer and a slice. We provided all three as extensions, so list patterns light up on any `IEnumerable<T>`. Note: each access enumerates (`ElementAt`, `Count()`), so this is about expressiveness, not performance."

**Output:**

```text
Guided by Gandalf, 6 others, and Boromir at the rear
Gandalf leads the way
```

### `03 - Keys - 00 - by name.cs`

**Shows:** A `string`-keyed indexer on `IEnumerable<Member>`: `fellowship["Legolas"]`.

**Output:**

```text
       Member
╭──────┬───────────╮
│ Name │ Value     │
├──────┼───────────┤
│ Name │ "Legolas" │
│ Race │ "Elf"     │
╰──────┴───────────╯

"Dwarf"
```

### `03 - Keys - 01 - multiple parameters.cs`

**Shows:** `this[TKey key, TValue fallback]` on `IReadOnlyDictionary<TKey, TValue>`, called as `ages["Gollum", 589]` and with a named argument, `ages["Treebeard", fallback: 9_000]`. The single-argument `ages["Frodo"]` still uses `Dictionary`'s own indexer.

**Say:** "`Dictionary` already has a one-parameter indexer, so the instance indexer wins for `ages["Frodo"]`. With two arguments it isn't applicable, so the compiler moves on to extensions."

**Output:** one table: `Frodo │ 50`, `Gollum │ 589`, `Treebeard │ 9000`.

### `04 - Setter - 00 - value - error.cs` (does not compile)

**Shows:** A setter on `extension(ref int value)`.

**Expect:** `CS9291: 'value': an automatically-generated parameter name conflicts with an extension parameter name`

**Say:** "A setter has an implicit `value` parameter, so don't call your receiver `value`."

### `04 - Setter - 01 - ref receiver.cs`

**Shows:** `extension(ref int bits)` with a getter and setter, treating an `int` as nine bit flags, one per walker. `fellowship[0] = false` (Gandalf falls in Moria), `fellowship[8] = false` (Boromir falls at Amon Hen).

**Say:** "`ref` receiver, so the setter mutates the caller's variable and not a copy. And the getter reads every walker back out of the bits."

**Output:**

```text
     Anonymous Type[9]
╭───┬───────────┬─────────╮
│ # │ Walker    │ Walking │
├───┼───────────┼─────────┤
│ 0 │ "Gandalf" │ False   │
│ 1 │ "Frodo"   │ True    │
│ 2 │ "Sam"     │ True    │
│ 3 │ "Merry"   │ True    │
│ 4 │ "Pippin"  │ True    │
│ 5 │ "Aragorn" │ True    │
│ 6 │ "Legolas" │ True    │
│ 7 │ "Gimli"   │ True    │
│ 8 │ "Boromir" │ False   │
╰───┴───────────┴─────────╯
```

### `05 - Gotchas - 00 - string - error.cs` (does not compile)

**Shows:** An extension `this[string]` on `string`.

**Expect:** `CS1503: Argument 1: cannot convert from 'string' to 'int'`

**Say:** "Extension indexers are never considered for strings and arrays. Their built-in indexers are special in the spec."

### `05 - Gotchas - 01 - instance wins.cs`

**Shows:** An extension `this[int]` on `List<T>` that would throw, and `this[T item]`. `fellowship[1]` uses `List<T>`'s own indexer; `fellowship["Aragorn"]` uses the extension.

**Output:** `"Frodo"`, `5`

## Q&A prep

- **Static indexers?** No. Indexers are instance members, so a receiver is required.
- **`params` in an extension indexer?** Allowed.
- **Which wins, an extension `Length` or an instance `Count`?** Lookup goes scope by scope: instance members first (`Length`, then `Count`), then extension scopes.
- **Expression trees?** Extension indexers can't be captured in expression trees.
