# 06 - Union Types (C# 15, bonus)

> A value that is exactly one of a fixed set of types, with compiler-checked exhaustiveness. No common base class required.

## The feature in one minute

- `public union Steed(Horse, Pony, Eagle);` declares a union of **case types**.
- Every case type converts implicitly to the union; nothing else does.
- Type patterns test the union's **contents**, and a `switch` that handles every case type is **exhaustive**: no discard arm, and a new case type produces a warning (CS8509) at every switch that misses it.
- Case types can be anything that converts to `object`: records, classes, structs, `int`, `string`, interfaces, type parameters, even other unions.
- A `union` declaration compiles to a **struct** marked `[Union]` that implements `IUnion`, with one constructor per case type and an `object? Value` property. Value-type cases are boxed in the generated form; custom unions can choose their own storage.
- `default(Steed)` has a `null` `Value`. Handle it with a `null` arm (not `_`, which would hide future missing cases).
- A union can have a body with members (no instance fields or auto-properties).
- Advanced: hand-written unions (`[Union]` + `IUnion`), class-based unions, non-boxing `TryGetValue`/`HasValue` access patterns.
- System.Text.Json serializes unions in .NET 11, see [`14 - System.Text.Json`](../14%20-%20System.Text.Json/README.md).

## Links

- What's new in C# 15: [Union types](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15#union-types)
- Language reference: [Union types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union)
- Feature specification: [Unions](https://learn.microsoft.com/dotnet/csharp/language-reference/proposals/csharp-15.0/unions)
- Runtime support: [UnionAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.unionattribute), [IUnion](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.iunion)
- Design history: [Discriminated unions working group overview](https://github.com/dotnet/csharplang/blob/main/meetings/working-groups/discriminated-unions/union-proposals-overview.md)

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-00`, `01-00`, `01-02` | ~3 min |
| Full | Everything | ~7 min |

## Steps

### `00 - Before - 00 - object - warning.cs`

**Shows:** The old way: `object` plus a `switch`. The compiler can't know the set of possibilities, and anything can be passed in, including `"a Balrog"`.

**Expect:** `warning CS8509: ... the pattern '_' is not covered.` and at run time:

```text
Shadowfax gallops across Rohan
Bill carries the luggage
Unhandled exception. System.Runtime.CompilerServices.SwitchExpressionException: Non-exhaustive switch expression failed to match its input.
Unmatched value was a Balrog.
```

**Say:** "You shall not pass... at run time. I want this at compile time."

### `01 - Union - 00.cs`

**Shows:** `public union Steed(Horse, Pony, Eagle);`, implicit conversions (`Steed steed = new Horse("Shadowfax")`), and an exhaustive switch with no discard.

**Output:**

```text
              Steed
╭───────┬────────────────────────╮
│ Name  │ Value                  │
├───────┼────────────────────────┤
│ Value │         Horse          │
│       │ ╭──────┬─────────────╮ │
│       │ │ Name │ Value       │ │
│       │ ├──────┼─────────────┤ │
│       │ │ Name │ "Shadowfax" │ │
│       │ ╰──────┴─────────────╯ │
╰───────┴────────────────────────╯

Shadowfax gallops across Rohan
Bill carries the luggage
Gwaihir flies to Mordor
```

**Point at:** the dump shows what a union *is*: a `Steed` wrapper whose `Value` holds the `Horse`.

### `01 - Union - 01 - balrog - error.cs` (does not compile)

**Expect:** `CS1503: Argument 1: cannot convert from 'string' to 'Steed'`

**Say:** "The Balrog doesn't even compile now."

### `01 - Union - 02 - missing case - warning.cs`

**Shows:** The `Eagle` arm removed.

**Expect:** `warning CS8509: ... For example, the pattern 'Eagle' is not covered.` (and the run crashes on the eagle)

**Say:** "Why didn't they just fly the eagles to Mordor? Even the compiler is asking."

### `01 - Union - 03 - default and null.cs`

**Shows:** `Steed nothing = default;`, `Value` is `null`, handled by a `null` arm.

**Output:** the `Steed` table with the `Horse` from step `01-00`, then a second one for the default steed:

```text
      Steed
╭───────┬───────╮
│ Name  │ Value │
├───────┼───────┤
│ Value │ null  │
╰───────┴───────╯

Shadowfax gallops across Rohan
No steed... second breakfast and walk
```

**Say:** "Prefer a `null` arm over `_`: a discard would silently swallow a case type you add next year."

### `02 - Any types - 00.cs`

**Shows:** `public union Age(int, string);`, a union of types with **nothing in common**, which is impossible with inheritance. Constant patterns (`111`) test the contents.

**Output:**

```text
     Age[3]
╭───┬──────────╮
│ # │ Value    │
├───┼──────────┤
│ 0 │ 50       │
│ 1 │ 111      │
│ 2 │ "Eldest" │
╰───┴──────────╯

50 years
Eleventy-one!
Eldest, older than the rivers and the trees
```

**Point at:** the quotes. `50` and `111` are `int` values, `"Eldest"` is a `string`, all in one `Age[]`.

### `03 - Members - 00.cs`

**Shows:** A union with a body: `Name` and `Ride()` implemented with `this switch { ... }`.

**Output:**

```text
                  Steed[4]
╭───┬────────────────────────┬─────────────╮
│ # │ Value                  │ Name        │
├───┼────────────────────────┼─────────────┤
│ 0 │         Horse          │ "Shadowfax" │
│   │ ╭──────┬─────────────╮ │             │
│   │ │ Name │ Value       │ │             │
│   │ ├──────┼─────────────┤ │             │
│   │ │ Name │ "Shadowfax" │ │             │
│   │ ╰──────┴─────────────╯ │             │
│ 1 │       Pony             │ "Bill"      │
│   │ ...                    │             │
│ 2 │        Eagle           │ "Gwaihir"   │
│   │ ...                    │             │
│ 3 │ null                   │ "Nobody"    │
╰───┴────────────────────────┴─────────────╯

Shadowfax gallops across Rohan
Bill carries the luggage
Gwaihir flies to Mordor
Nobody walks
```

**Point at:** the `Name` column. The union's own member shows up next to `Value`, and it works for the default steed too.

### `04 - Generic - 00.cs`

**Shows:** `public union Result<T>(T, Failure) where T : notnull;`, with a type parameter as a case type and implicit conversions from both `int` and `Failure` in `Climb`.

**Output:**

```text
Failed: The snow is too deep, we must go through Moria
Climbed! It took 10 days
```

**Note:** without `where T : notnull`, `T` might be null, so the compiler asks for a `null` arm (CS8655).

## Q&A prep

- **Unions vs closed hierarchies?** Unions compose *existing, unrelated* types. Closed hierarchies restrict the *subclasses* of your own base type. See [`07 - Closed Hierarchies`](../07%20-%20Closed%20Hierarchies/README.md).
- **Is it a struct or a class?** The generated union is a struct. A custom class-based union is possible.
- **Boxing?** The generated form boxes value-type cases. Custom unions can implement `TryGetValue`/`HasValue` to avoid it.
