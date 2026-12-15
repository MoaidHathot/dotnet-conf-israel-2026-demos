# 12 - LINQ Join improvements (.NET 11, bonus)

> Joins without the boilerplate result selector, plus the missing `FullJoin`.

## The feature in one minute

- New overloads of `Join`, `LeftJoin`, `RightJoin` and `FullJoin` **without a result selector** return tuples, so you can deconstruct them directly: `foreach (var (member, homeland) in fellowship.Join(homelands, ...))`.
- **`FullJoin`** is new: every element from both sides, with `default` (usually `null`) on the side that has no match.
- `LeftJoin`/`RightJoin` arrived in .NET 10 with result selectors. .NET 11 adds the tuple overloads.
- The new `GroupJoin` overload (no result selector) returns `IEnumerable<IGrouping<TOuter, TInner>>`, where `Key` is the outer element. Note: it's an `IGrouping`, not a tuple.
- The new overloads take an optional `IEqualityComparer<TKey>`.
- Available on `Enumerable`, `Queryable` and `AsyncEnumerable`.

## Links

- What's new in .NET 11 libraries: [LINQ join improvements](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/libraries#linq-join-improvements)
- API docs: [Enumerable.Join](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.join), [Enumerable.LeftJoin](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.leftjoin), [Enumerable.RightJoin](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.rightjoin), [Enumerable.FullJoin](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.fulljoin), [Enumerable.GroupJoin](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupjoin)

## Data used in every step

Members: Frodo and Sam (Hobbit), Legolas (Elf), Gimli (Dwarf), Gollum (Stoor, no homeland). Homelands: Hobbit, Elf, Dwarf and Ent (no member).

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-00`, `00-01`, `02-00` | ~2 min |
| Full | Everything | ~4 min |

## Steps

### `00 - Join - 00 - result selector.cs`

**Shows:** The classic `Join` and the result selector everybody writes: `(member, homeland) => (member, homeland)`.

**Output:**

```text
Frodo -> The Shire
Sam -> The Shire
Legolas -> Lothlorien
Gimli -> Erebor
```

### `00 - Join - 01 - tuples.cs`

**Shows:** `fellowship.Join(homelands, member => member.Race, homeland => homeland.Race)`, no result selector, deconstructed in the `foreach`. Same output.

### `01 - LeftJoin and RightJoin - 00.cs`

**Shows:** Tuple-returning `LeftJoin` (Gollum gets no homeland) and `RightJoin` (Fangorn gets nobody).

**Output:**

```text
LeftJoin:
  ...
  Gollum -> (no homeland)
RightJoin:
  ...
  (nobody) <- Fangorn
```

### `02 - FullJoin - 00.cs`

**Shows:** `FullJoin`: both unmatched sides.

**Output:**

```text
Frodo      <-> The Shire
Sam        <-> The Shire
Legolas    <-> Lothlorien
Gimli      <-> Erebor
Gollum     <-> (no homeland)
(nobody)   <-> Fangorn
```

**Say:** "Before .NET 11, a full outer join in LINQ to Objects was a left join, a right join, a `Union` and a headache."

### `03 - GroupJoin - 00.cs`

**Shows:** The new `GroupJoin` overload returns `IGrouping<Homeland, Member>`.

**Output:**

```text
The Shire: Frodo, Sam
Lothlorien: Legolas
Erebor: Gimli
Fangorn:
```

### `04 - Comparer - 00.cs`

**Shows:** Homeland keys in UPPERCASE, joined with `StringComparer.OrdinalIgnoreCase` passed to the tuple-returning `LeftJoin`.
