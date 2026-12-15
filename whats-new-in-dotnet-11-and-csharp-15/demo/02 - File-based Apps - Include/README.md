# 02 - File-based Apps: `#:include`, DLLs, `#:ref`, `dotnet format`, fast launch (.NET 11 SDK)

> .NET 10 gave us `dotnet run app.cs`. In .NET 11 that script is allowed to grow up: split it across files, reference DLLs and other file-based libraries, format it, and launch it about 2x faster.

## The feature in one minute

- **`#:include <path>`** adds files to the app. It accepts literal paths, quoted paths with spaces, globs (`Models/*.cs`, `shared/**/*.cs`) and MSBuild properties (`$(MSBuildProjectName).*.cs`).
- The item type comes from the extension: `.cs` to `Compile`, `.resx` to `EmbeddedResource`, `.json` to `None`, `.razor` to `Content`, `.dll` to `Reference`.
- An included `.cs` file can add types and namespaces, but **not top-level statements** (CS8802): there's one entry point.
- **Directives inside included files apply to the whole app.** `#:sdk`, `#:property` and `#:package` may appear in several files only when the values match, so a helper file can declare its own dependencies.
- **Multi-file apps should mark their entry point with a shebang** (`#!/usr/bin/env dotnet`). Without it you get CA2266.
- **`#:include libs/MyLibrary.dll`** references a compiled DLL directly (.NET 11, no feature flag).
- **`#:ref lib/Library.cs`** references another file-based app/library. It's built **separately** and referenced like a project, so it's a separate assembly and `internal` members are invisible. The library needs `#:property OutputType=Library`. `dotnet reference add --file app.cs lib/Library.cs` writes the directive for you.
- **`dotnet format app.cs`** formats a file-based app.
- **Fast launch:** the .NET 11 `dotnet` CLI is Native AOT compiled. For an unchanged file-based app it launches the cached build output directly, without starting the managed CLI.
- Availability: `#:include` for `.cs` files also shipped in SDK 10.0.300+. DLL includes, `#:ref`, `dotnet format` support and the fast launch path are .NET 11.

## Links

- What's new in the .NET 11 SDK: [File-based apps split across files](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#file-based-apps-split-across-files), [Include DLLs in file-based apps](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#include-dlls-in-file-based-apps), [Reuse Native AOT build outputs](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#file-based-apps-reuse-native-aot-build-outputs), [`dotnet reference` support](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#dotnet-reference-support-for-file-based-apps), [NativeAOT CLI entry point](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#nativeaot-entry-point-for-the-dotnet-cli)
- File-based apps docs: [`#:include`](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#include), [`#:ref`](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#ref), [Manage references](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#manage-references), [Format code](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#format-code), [Reuse Native AOT build outputs](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#reuse-native-aot-build-outputs), [Build caching](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#build-caching), [Shell execution (shebang)](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#shell-execution)
- Code analysis rule: [CA2266: File-based program entry point should start with '#!'](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca2266)

## Before the talk

`03 - Include DLL - 00.cs` needs the DLL. Build it once (`../prewarm.ps1` does this for you):

```powershell
dotnet build lib/Palantir.cs -o libs
```

`libs/` is git-ignored.

## Folder layout

| Path | Role |
| --- | --- |
| `NN - *.cs` | The steps (entry points), run them with `dotnet run "<file>"` |
| `Models/Member.cs`, `Models/Quest.cs` | Types that get `#:include`d |
| `Helpers/Narrator.cs` | Helper that gets `#:include`d |
| `Helpers/Chronicle.cs` | Helper that declares its **own** `#:package Humanizer.Core@2.14.1` |
| `Riddles/SpeakFriend.cs` | A file with top-level statements, which can't be included |
| `lib/Palantir.cs` | A file-based **library** (`#:property OutputType=Library`), used by `#:ref` and built into `libs/Palantir.dll` |

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-00`, `01-00`, `01-01`, `01-02`, `03-00`, `04-00` | ~5 min |
| Medium | Short + `02-00`, `04-01`, `06-00` | ~8 min |
| Full | Everything | ~11 min |

## Steps

### `00 - Single file - 00.cs`

**Shows:** The .NET 10 starting point: one file with top-level statements plus `Race`, `Member`, `Quest` and `Narrator`.

**Say:** "File-based apps, quick recap: no `.csproj`, `dotnet run app.cs`, or even just `dotnet app.cs`. Great for scripts. But scripts grow, and soon this file is 500 lines."

**Output:**

```text
[Narrator] The Council of Elrond has spoken: Destroy the One Ring! From Rivendell to Mount Doom.
           Member[9]
╭───┬───────────┬─────────────╮
│ # │ Name      │ Race        │
├───┼───────────┼─────────────┤
│ 0 │ "Frodo"   │ Race.Hobbit │
│ 1 │ "Sam"     │ Race.Hobbit │
│ 2 │ "Merry"   │ Race.Hobbit │
│ 3 │ "Pippin"  │ Race.Hobbit │
│ 4 │ "Gandalf" │ Race.Maia   │
│ 5 │ "Aragorn" │ Race.Man    │
│ 6 │ "Boromir" │ Race.Man    │
│ 7 │ "Legolas" │ Race.Elf    │
│ 8 │ "Gimli"   │ Race.Dwarf  │
╰───┴───────────┴─────────────╯
```

### `01 - Include - 00 - warning.cs`

**Shows:** The types moved to `Models/` and `Helpers/`, pulled in with three `#:include` directives. Same output.

**Expect:** `warning CA2266: File-based program entry point should start with '#!'`

**Say:** "Once an app has several files, tools need to know which one is the entry point. The convention is the Unix shebang."

### `01 - Include - 01 - shebang.cs`

**Shows:** `#!/usr/bin/env dotnet` as the first line. The warning is gone, and on Linux/macOS you can `chmod +x` the file and run it directly.

### `01 - Include - 02 - glob.cs`

**Shows:** `#:include Models/*.cs`.

**Say:** "Globs work, and MSBuild properties too. Caveat from the docs: with a glob, the file-based build cache is currently disabled, so every run rebuilds."

### `01 - Include - 03 - top-level statements - error.cs` (does not compile)

**Shows:** Including `Riddles/SpeakFriend.cs`, which itself has a top-level statement.

**Expect:** `CS8802: Only one compilation unit can have top-level statements.` (reported in both files)

**Say:** "`#:include` adds code to *this* app. It doesn't merge two apps."

### `02 - Directives in includes - 00.cs`

**Shows:** `Helpers/Chronicle.cs` declares `#:package Humanizer.Core@2.14.1` itself. The entry point declares the same package because it also uses Humanizer.

**Say:** "A helper file can carry its own dependencies. If two files declare the same package with the same version, that's fine."

**Output:**

```text
[Narrator] The Council of Elrond has spoken: Destroy the One Ring! From Rivendell to Mount Doom.
[Narrator] Once there were twenty rings of power.
[Narrator] The quest began 17 days ago.
```

### `02 - Directives in includes - 01 - version conflict - error.cs` (does not compile)

**Shows:** The entry point asks for `Humanizer.Core@3.0.10`, the helper for `2.14.1`.

**Expect:** `Helpers\Chronicle.cs(1): error: Duplicate directives are not supported: #:package Humanizer.Core`

### `03 - Include DLL - 00.cs`

**Shows:** `#:include libs/Palantir.dll`, a plain compiled DLL reference.

**Say:** "Got a DLL from a vendor, or from a build? Include it. It's mapped to a `Reference` item and copied next to the app."

**Output:** `Pippin looks into the Palantir... and sees the Eye of Sauron!`

### `04 - Ref - 00.cs`

**Shows:** `#:ref lib/Palantir.cs`, referencing the library's **source**. The SDK builds it as its own project.

**Say:** "Show `lib/Palantir.cs`: it's a file-based app too, with `#:property OutputType=Library`. With `#:ref` you get project-reference semantics: a separate assembly, built and cached separately. You can also run `dotnet reference add --file app.cs lib/Palantir.cs` to add the directive."

**Output:**

```text
Aragorn looks into the Palantir... and sees the Eye of Sauron!
The Palantir lives in its own assembly: Palantir
```

### `04 - Ref - 01 - internal - error.cs` (does not compile)

**Shows:** Using `Stone.Secret`, which is `internal`.

**Expect:** `CS0117: 'Stone' does not contain a definition for 'Secret'`

**Say:** "That's the difference between `#:include` and `#:ref`: include is the same compilation, ref is a separate assembly."

### `05 - dotnet format - 00.cs`

**Shows:** A deliberately messy file. **This step rewrites the file**, so reset it afterwards.

```powershell
dotnet format "05 - dotnet format - 00.cs" --verify-no-changes   # lists WHITESPACE errors, non-zero exit code (CI gate)
dotnet format "05 - dotnet format - 00.cs"                       # fixes the file in place
../reset.ps1                                                     # puts the messy version back (your formatted copy is kept in git stash)
```

**Watch out:** if your editor formats on save, opening and saving this file "fixes" it before the demo.

### `06 - Fast launch - 00.cs`

**Shows:** The Native AOT CLI fast path. Build once, then time repeated launches of the unchanged app:

```powershell
dotnet build "06 - Fast launch - 00.cs"
Measure-Command { dotnet "06 - Fast launch - 00.cs" } | Select-Object TotalMilliseconds

$env:DOTNET_CLI_ENABLEAOT = 'false'   # force the managed CLI path
Measure-Command { dotnet "06 - Fast launch - 00.cs" } | Select-Object TotalMilliseconds
Remove-Item Env:DOTNET_CLI_ENABLEAOT  # or ../reset.ps1, which also clears it
```

**Measured on the demo machine (average of 5 launches):** about 200 to 270 ms with the .NET 11 AOT CLI, about 550 to 600 ms with `DOTNET_CLI_ENABLEAOT=false`, and about 430 to 470 ms with SDK 10.0.405.

**Say:** "The `dotnet` CLI itself is now a native executable. For an unchanged file-based app it doesn't even boot the managed CLI. If the cache doesn't match the command, it falls back to the managed path."

## Q&A prep

- **Can an included file be a `.json` config?** Yes (`None` item), but it isn't copied to the output by default.
- **Where does the build output go?** `%TEMP%/dotnet/runfile/<app>-<hash>/`. With the SDK artifacts layout it goes under the repo's artifacts folder. `dotnet clean file-based-apps` clears the cache.
- **Can I still convert to a project?** `dotnet project convert app.cs`.
- **Concurrent runs of the same app?** Build first (`dotnet build app.cs`), then use `dotnet run app.cs --no-build`.
