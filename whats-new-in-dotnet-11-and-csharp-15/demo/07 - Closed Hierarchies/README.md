# 07 - Closed Hierarchies (C# 15, bonus)

> `closed` fixes the set of direct subclasses at compile time, so a `switch` over them is exhaustive, no default arm needed.

## The feature in one minute

- `public closed record Realm;` marks a class (or record class) as **closed**: direct subclasses may only be declared in the **same assembly**.
- A closed class is implicitly `abstract`. It can't be combined with `sealed`, `static` or an explicit `abstract` (CS9381).
- A `switch` that handles every **direct** descendant is exhaustive. Add a new subclass and every incomplete switch warns (CS8509).
- Deriving from a closed type in another assembly is an error (CS9382).
- Closedness is **not transitive**: mark intermediate classes `closed` too if you want exhaustiveness further down.
- A type parameter constrained to a closed type gets the same exhaustiveness.
- System.Text.Json can infer polymorphism from a closed hierarchy, see [`14 - System.Text.Json`](../14%20-%20System.Text.Json/README.md).

## Links

- What's new in C# 15: [Closed hierarchies](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15#closed-hierarchies)
- Language reference: [`closed` modifier](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/closed), [Closed hierarchy patterns](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns#closed-hierarchy-patterns)
- Feature specification: [Closed hierarchies](https://learn.microsoft.com/dotnet/csharp/language-reference/proposals/csharp-15.0/closed-hierarchies)

## Folder layout

`lib/Realms.cs` is a file-based **library** (`#:property OutputType=Library`) with a closed `Realm` hierarchy, used through `#:ref` to show the cross-assembly rules.

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-00`, `01-00`, `01-01` | ~3 min |
| Full | Everything | ~6 min |

## Steps

### `00 - Before - 00 - abstract - warning.cs`

**Shows:** An `abstract record Realm` with three subclasses and a switch that handles all three.

**Expect:** `warning CS8509: ... the pattern '_' is not covered.`

**Say:** "I handled every realm, but `abstract` doesn't tell the compiler the list is complete. Anyone, in any assembly, can add one."

### `01 - Closed - 00.cs`

**Shows:** `abstract` replaced by `closed`. The warning disappears.

**Output:**

```text
Green hills and second breakfasts
Ruled by the steward Denethor
One does not simply walk into Mordor
```

### `01 - Closed - 01 - new realm - warning.cs`

**Shows:** A new `Rohan(string King) : Realm`.

**Expect:** `warning CS8509: ... For example, the pattern 'Rohan' is not covered.` (and the Rohan call crashes at run time)

**Say:** "The compiler shows me every switch I need to update. That's the real value: refactoring safety."

### `02 - Other assembly - 00.cs`

**Shows:** Consuming the closed hierarchy from `lib/Realms.cs` through `#:ref`. Exhaustiveness works across the assembly boundary.

**Output:** `Ruled by the steward Denethor`

### `02 - Other assembly - 01 - derive - error.cs` (does not compile)

**Shows:** Trying to add `Rohan : Realm` in *this* assembly.

**Expect:** `CS9382: 'Rohan': cannot use a closed type 'Realm' from another assembly as a base type.`

### `03 - Nested - 00 - not transitive - warning.cs`

**Shows:** `closed record Realm` -> `Shire`, `abstract record Kingdom` -> `Gondor`, `Rohan`. The switch over `Realm` is exhaustive, the switch over `Kingdom` isn't.

**Expect:** `warning CS8509: ... the pattern '_' is not covered.` (on the `Kingdom` switch)

### `03 - Nested - 01 - closed.cs`

**Shows:** `closed record Kingdom : Realm`, so both switches are exhaustive.

**Output:**

```text
A kingdom of Men
Ruled by King Theoden
```

## Q&A prep

- **Closed hierarchies vs unions?** Closed: one base type, inheritance, shared members, your own types. Unions: unrelated existing types (even `int` and `string`), no common base.
- **Structs?** No, `closed` applies to classes and record classes only.
- **Is `closed` a breaking keyword?** It's contextual. Use `@closed` where it would be ambiguous.
