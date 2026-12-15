# 03 - File-based Apps: quoted `#:property` values and item metadata (.NET 11 SDK)

> Directives grow up: real quoting for property values, and MSBuild item metadata on `#:package`, `#:project` and `#:ref`.

## The feature in one minute

- **Quoted property values:** `#:property AssemblyTitle="Council of Elrond"`. Values can contain spaces and MSBuild expressions: `"$(AssemblyTitle), built for $(TargetFramework)"`.
  - SDK 10 rejected quotes: `Directives currently cannot contain double quotes (")`.
  - The unquoted form with spaces still works in .NET 11, but it's deprecated: **CA2267**.
  - Property names can no longer contain `:` (`#:property Foo:Bar=value` is an error).
- **Item metadata:** `#:package`, `#:project` and `#:ref` accept trailing `Name=Value` pairs, space-separated, quoted when the value has spaces. That's exactly the metadata you'd put on a `<PackageReference>` or `<ProjectReference>` in a `.csproj`.
  - `Aliases=X` together with `extern alias X;` solves "the same type exists in two references".
  - `ExcludeAssets=compile` keeps a (transitive) package out of your compilation. It's Microsoft's documented fix for the .NET 10 `System.Linq.Async` conflict.

## Links

- What's new in the .NET 11 SDK: [Quoted values and item metadata in file-based directives](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#quoted-values-and-item-metadata-in-file-based-directives)
- File-based apps docs: [`#:property`](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#property), [Item metadata](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#item-metadata), [`#:ref`](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#ref)
- Code analysis rule: [CA2267](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca2267)
- C#: [`extern alias`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/extern-alias)
- Metadata reference: [PackageReference metadata](https://learn.microsoft.com/nuget/consume-packages/package-references-in-project-files), [ProjectReference metadata](https://learn.microsoft.com/visualstudio/msbuild/common-msbuild-project-items#projectreference)
- The real-world conflict: [Breaking change: System.Linq.AsyncEnumerable in .NET 10](https://learn.microsoft.com/dotnet/core/compatibility/core-libraries/10.0/asyncenumerable)

## Folder layout

| Path | Role |
| --- | --- |
| `NN - *.cs` | The steps (entry points) |
| `lib/Elves.cs` | File-based library, `namespace RingsOfPower; public static class Ring` ("Three") |
| `lib/Dwarves.cs` | File-based library, the **same** `RingsOfPower.Ring` ("Seven") |
| `Men/Men.csproj` + `Men/Ring.cs` | Classic project, the **same** `RingsOfPower.Ring` again ("Nine") |

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-01`, `01-00`, `01-01` | ~3 min |
| Medium | Short + `00-00`, `02-00`, `02-01` | ~5 min |
| Full | Everything | ~7 min |

## Steps

### `00 - Property - 00 - unquoted - warning.cs`

**Shows:** `#:property AssemblyTitle=Council of Elrond` (spaces, no quotes). The app reads its own assembly attributes.

**Expect:** `warning CA2267: Wrap the value of the '#:property' directive in quotes; the unquoted-whitespace form is deprecated`

**Output:**

```text
                      Anonymous Type
╭─────────────┬───────────────────────────────────────────╮
│ Name        │ Value                                     │
├─────────────┼───────────────────────────────────────────┤
│ Title       │ "Council of Elrond"                       │
│ Company     │ "00 - Property - 00 - unquoted - warning" │
│ Description │ null                                      │
╰─────────────┴───────────────────────────────────────────╯
```

**Point at:** `Company` is the default (the assembly name) and `Description` is `null`: only `AssemblyTitle` was set.

### `00 - Property - 01 - quoted.cs`

**Shows:** Quoted values for `AssemblyTitle`, `Company` and `Description`.

**Say:** "In .NET 10, this exact file fails with *Directives currently cannot contain double quotes*. Now it's the recommended form."

**Output:**

```text
                     Anonymous Type
╭─────────────┬────────────────────────────────────────╮
│ Name        │ Value                                  │
├─────────────┼────────────────────────────────────────┤
│ Title       │ "Council of Elrond"                    │
│ Company     │ "The Fellowship of the Ring"           │
│ Description │ "One does not simply walk into Mordor" │
╰─────────────┴────────────────────────────────────────╯
```

### `00 - Property - 02 - expressions.cs`

**Shows:** MSBuild expressions inside a quoted value: `Description="$(AssemblyTitle), built for $(TargetFramework) with SDK $(NETCoreSdkVersion)"`.

**Output:** the same table, now with `Description │ "Council of Elrond, built for net11.0 with SDK 11.0.101"`.

**Optional:** Property functions work too, for example `$([MSBuild]::ValueOrDefault('$(QUEST)', 'Destroy the One Ring'))` reads an environment variable with a default. That runs at *build* time, so an environment variable set with `dotnet run -e` (next folder) does **not** affect it.

### `01 - Aliases - 00 - conflict - error.cs` (does not compile)

**Shows:** `#:ref lib/Elves.cs`, `#:ref lib/Dwarves.cs` and `#:project Men/Men.csproj`. All three define `RingsOfPower.Ring`.

**Expect:** `CS0433: The type 'Ring' exists in both 'Dwarves, ...' and 'Elves, ...'`

**Say:** "Three references, one type name. Classic. In a `.csproj` you'd add `Aliases` metadata to the reference. Until now a file-based app had no way to express that."

### `01 - Aliases - 01 - aliases.cs`

**Shows:** `#:ref lib/Elves.cs Aliases=Elves`, `#:ref lib/Dwarves.cs Aliases=Dwarves`, `#:project Men/Men.csproj Aliases=Men`, plus `extern alias` and using-aliases (`using ElvenRings = Elves::RingsOfPower.Ring;`). The app also declares its **own** `RingsOfPower.Ring`, the One Ring, which lives in the global alias.

**Say:** "Metadata goes at the end of the directive, `Name=Value`. Three Rings for the Elven-kings, Seven for the Dwarf-lords, Nine for Mortal Men... and One, in this very file."

**Output:**

```text
Three Rings for the Elven-kings under the sky,
Seven for the Dwarf-lords in their halls of stone,
Nine for Mortal Men doomed to die,
One for the Dark Lord on his dark throne
```

**Tip:** `Elves::RingsOfPower.Ring.Count` can't be written directly inside an interpolation hole, because `:` starts a format specifier there. That's one reason for the using-aliases (C# 12 "alias any type").

### `02 - Package metadata - 00 - conflict - error.cs` (does not compile)

**Shows:** A *real* conflict: `#:package System.Linq.Async@6.0.3` on .NET 11. Since .NET 10, LINQ for `IAsyncEnumerable<T>` is built in (`System.Linq.AsyncEnumerable`), and the old community package defines the same extension methods.

**Expect:** `CS0121: The call is ambiguous between ... 'System.Linq.AsyncEnumerable.Where<TSource>(...) [...System.Linq.Async.dll]' and '... [...System.Linq.AsyncEnumerable.dll]'`

**Say:** "This happens in real apps, often through a *transitive* dependency you never asked for."

### `02 - Package metadata - 01 - Aliases.cs`

**Shows:** `#:package System.Linq.Async@6.0.3 Aliases=Ix`. The package's types move out of the global namespace, so `Where` (and `ToListAsync`) bind to the built-in ones, and the package is still reachable explicitly: `Ix::System.Linq.AsyncEnumerable.CountAsync(...)`.

**Output:**

```text
╭───┬──────────────╮
│ # │ List<string> │
├───┼──────────────┤
│ 0 │ "Frodo"      │
│ 1 │ "Gandalf"    │
│ 2 │ "Aragorn"    │
│ 3 │ "Legolas"    │
│ 4 │ "Gimli"      │
╰───┴──────────────╯

Ix still counts 6 members, when you ask for it explicitly
```

### `02 - Package metadata - 02 - ExcludeAssets.cs`

**Shows:** `#:package System.Linq.Async@6.0.3 ExcludeAssets=compile`, the fix recommended in the official .NET 10 breaking-change article: the package stays in the graph (other packages can use it at run time), but it's not part of your compilation.

**Output:** the same `List<string>` table.

**Say:** "Any metadata you know from `PackageReference` works: `ExcludeAssets`, `PrivateAssets`, `GeneratePathProperty`, and so on."

**Bonus (verified):** combine both features of this folder:

```csharp
#:package Humanizer.Core@2.14.1 PrivateAssets=all GeneratePathProperty=true
#:property Description="Humanizer lives in $(PkgHumanizer_Core)"
```

`GeneratePathProperty=true` creates the `$(PkgHumanizer_Core)` MSBuild property, and the quoted `#:property` value expands it to the package folder.

## Q&A prep

- **Can I quote metadata values?** Yes, quote values that contain spaces.
- **Do I need quotes for simple values?** No. `#:property PublishAot=false` is still fine.
- **Can I edit these directives from the CLI?** `dotnet package add <id> --file app.cs` and `dotnet reference add --file app.cs <path>` write the directives for you.
