# 08 - Labeled `break` and `continue` (C# 15, bonus)

> Name the loop you want to leave. No more Boolean flags, no more `goto`.

## The feature in one minute

- Put a label directly on a loop (`for`, `foreach`, `while`, `do`) or a `switch` statement: `search: foreach (...)`.
- `break search;` exits that statement; `continue search;` starts its next iteration.
- Without a label, `break`/`continue` behave exactly as before (innermost statement).
- Only the statement **immediately** labeled counts (`a: b: while (...)` labels the loop with `b` only).
- `finally` blocks still run when you jump out.
- Style rule **IDE0410** flags the flag-variable and `goto` patterns that a labeled jump can replace.
- Same idea as Java, JavaScript, Kotlin, Swift, Rust and Go.

## Links

- What's new in C# 15: [Labeled break and continue](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15#labeled-break-and-continue)
- Language reference: [Jump statements](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/jump-statements)
- Feature specification: [Labeled break and continue](https://learn.microsoft.com/dotnet/csharp/language-reference/proposals/csharp-15.0/labeled-break-continue)
- Style rule: [IDE0410](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/style-rules/ide0410)
- Champion issue: [dotnet/csharplang#9875](https://github.com/dotnet/csharplang/issues/9875)

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-00`, `01-00` | ~2 min |
| Full | Everything | ~4 min |

## Steps

### `00 - Before - 00 - flag.cs`

**Shows:** Searching a grid of Middle-earth for Gollum with nested loops, and the `found` flag you have to check at every level.

**Output:**

```text
Searching Shire...
...
Searching Moria...
Gollum was hiding in Moria
```

### `00 - Before - 01 - goto.cs`

**Shows:** The `goto Found;` alternative.

**Say:** "Works, but the label sits *after* the loops, and to *continue* an outer loop you'd need a second label just before its closing brace. Easy to break during maintenance."

### `01 - break - 00.cs`

**Shows:** `search: foreach (...)` and `break search;`. Same output, no flag, no `goto`.

### `02 - continue - 00.cs`

**Shows:** One label, both jumps: `continue journey;` skips the rest of a region (Caradhras is snowed in), `break journey;` ends the whole journey (One does not simply walk into Mordor).

**Output:**

```text
Visiting Shire
Visiting Bree
Visiting Weathertop
Visiting Rivendell
  The pass of Caradhras is blocked by snow, skipping this region
Visiting Rohan
Visiting Gondor
  One does not simply walk into Mordor
```

### `03 - switch - 00.cs`

**Shows:** The classic trap: inside a `switch`, a plain `break` only leaves the `switch`. `break march;` leaves the **loop** from inside the switch (the eagles arrive).

**Output:**

```text
Day 1: walking...
  ...and the sun sets
Day 2: walking...
  ...and the sun sets
Day 3: what about second breakfast?
Day 4: walking...
  ...and the sun sets
Day 5: The Eagles are coming!
Arrived on day 5
```

**Say:** "Plain `continue` already targeted the loop. It was `break` that we could never aim."
