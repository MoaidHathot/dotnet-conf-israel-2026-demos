# Demos: What's new in .NET 11 and C# 15

Every demo is a **file-based app**: a single `.cs` file you run with `dotnet run`, no project file. This replaces the LINQPad files I used in previous years ([2023 demos](https://github.com/MoaidHathot/dotnet-conf-israel-2023/tree/main/whats-new-in-c%23-12/demo)).

Same style as always: **one folder per feature, one complete file per incremental step**. Each step is the previous step plus a small change, so you can stop at any step, skip ahead, or jump back. Every folder has a `README.md` with the feature summary, links, a short/medium/full path with time estimates, and per step: what it shows, what to say, and the expected output or compiler error.

## Prerequisites

- **.NET SDK 11.0.100 or later** (verified with SDK 11.0.101, runtime 11.0.1, on Windows).
- `git` on the `PATH` (folder 05 queries this repository).
- Windows for `09 - Static Interface Members on Older Runtimes` (.NET Framework 4.8) and `05 - Process Run and Capture/05 - KillOnParentExit - 00.cs`.
- For the "before" side of folder 16 (`dnx`): a .NET SDK 10.0.1xx and an 8.0.x SDK next to SDK 11 (verified with 10.0.116 and 8.0.428).
- Internet the first time, for NuGet packages (Humanizer.Core, System.Linq.Async, Microsoft.Extensions.Logging.Console, ModelContextProtocol, Microsoft.Extensions.Hosting, the .NET Framework reference assemblies). `prewarm.ps1` restores them all ahead of time.

## Running a step

```powershell
cd "00 - Collection Expression Arguments"
dotnet run "01 - HashSet - 01 - with comparer.cs"

# shorthand for an unchanged, already-built app (fastest launch):
dotnet "01 - HashSet - 01 - with comparer.cs"
```

File names contain spaces, so quote them. Tab completion works: `dotnet run 01<Tab>`.

## Conventions

| Pattern | Meaning |
| --- | --- |
| `NN - Group - NN[ - detail].cs` | A step. Sort order is presentation order. |
| `... - error.cs` | **Does not compile on purpose.** The compiler error is the point of the step. |
| `... - warning.cs` | Compiles, and the **warning** is the point of the step. |
| Sub-folders (`Models/`, `Helpers/`, `lib/`, `Men/`, ...) | Files pulled in by steps through `#:include`, `#:ref` or `#:project`, or places you `cd` into (`Bree/` and `Moria/` in folder 16). Not steps themselves. |
| `#!/usr/bin/env dotnet` on line 1 | Marks the entry point of multi-file apps (see CA2266 in folder 02). On Linux/macOS, `chmod +x` and run the file directly. |
| `<step>.run.json` | Launch profiles for a file-based app (folder 04). |

## Output: `.Dump()` with Dumpify

Demo output uses [Dumpify](https://github.com/MoaidHathot/Dumpify) 0.8.0: `.Dump()` on any value renders it as a table in the terminal, the way `.Dump()` worked in LINQPad. It's an output utility, not part of any demo, so it's wired in once and never appears in the demo files:

| File | What it does |
| --- | --- |
| [`Directory.Build.targets`](Directory.Build.targets) | Adds the `Dumpify` package, `global using Dumpify;` and `DumpifyDefaults.cs` to every demo **app** (exe, modern .NET). Libraries and the .NET Framework steps are left alone, and folder 16's MCP server opts out with its own empty `Directory.Build.targets` (its stdout belongs to the MCP protocol). File-based apps honor `Directory.Build.*` files, which is itself a nice file-based apps fact to mention. |
| [`DumpifyDefaults.cs`](DumpifyDefaults.cs) | The only configuration: collections of objects render as **columns** (Dumpify 0.8.0's horizontal, LINQPad-style layout), single objects keep the default rows. |

How the demos use it:

- `value.Dump();` almost everywhere. Collections show their **runtime type** in the header (for example `HashSet<string>` or `<>z__ReadOnlyArray<string>`), which is often worth pointing at.
- `value.Dump("label")` only when several outputs of the same type need telling apart. The label is printed under the table.
- Several related scalars go into one anonymous object, for example `new { FRODO = ages["FRODO"], bilbo = ages["bilbo"] }.Dump();`, so the member names act as labels.
- Narrative or streaming output (the narrator, the Rings poem, `switch` results, live `ping` lines, JSON text, stack traces, logs) stays on `Console.WriteLine`. So do steps where Dumpify would add noise or cost: LINQ join tuples, the fast-launch timing, and the `FORCE_COLOR` logger.

Per-dump override, if you ever need one (no demo does): the global rule beats a plain `TableLayout` setting, so use a per-dump rule, for example `value.Dump(tableConfig: new TableConfig().SetLayoutWhen(context => true, TableLayout.Vertical))` to switch one dump back to rows.

Copying a single step out of this folder? Add `#:package Dumpify@0.8.0` and `using Dumpify;` at the top.

**Use a UTF-8 console.** Dumpify (Spectre.Console) draws rounded tables in a UTF-8 console and falls back to square borders in a legacy code page such as 437. .NET 11's fast launch path keeps the console's code page, while the managed `dotnet run` path (builds, launch profiles) switches to UTF-8, so in a code page 437 console the tables change shape from run to run. `./reset.ps1` switches the console to UTF-8; to make it permanent, add `[Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)` to your PowerShell profile.

## Before the talk

```powershell
./prewarm.ps1                 # all folders, ~6-10 minutes
./prewarm.ps1 -Filter '0[0-5]*'   # only the core demos
```

`prewarm.ps1` builds `02 - File-based Apps - Include/libs/Palantir.dll` and packs folder 16's tool and MCP server into its local feed, then builds **every step** so nothing compiles or restores on stage, and **verifies** each one: `- error.cs` steps must fail, `- warning.cs` steps must warn, and every other step must compile **without warnings** (because `dotnet run` prints warnings on stage). It also prints **stage warnings** for machine problems that would break a demo (folder 16: a missing pinned SDK, or an ambiguous `dotnet new mcpserver`). Run it again after any SDK update.

## Reset before (and between) demos

Some steps change things on purpose (`dotnet format` rewrites a file), some leave things behind (the web app keeps port 5050, a `ping` outlives its parent), and some steps ask you to set variables in your session. One command puts everything back:

```powershell
./reset.ps1           # from the demo folder
../reset.ps1          # from inside a topic folder
./reset.ps1 -WhatIf   # dry run: show what would happen, change nothing
./reset.ps1 -Prewarm  # reset, then run prewarm.ps1 (full rebuild and verification)
```

| What | How |
| --- | --- |
| Leftover processes | Stops demo apps that are still running (any file-based app from these folders, for example `02 - Web - 00` on port 5050 or a step waiting for Enter), `ping 127.0.0.1` processes, and folder 16's MCP server if a client left it behind. Nothing else is touched. |
| Changed files | Restores **every** demo file to its committed state: live edits, `dotnet format`, `dotnet reference add`, even deleted steps. Your changes are **saved with `git stash`**, not discarded: `git stash pop` brings them back. Files that were never committed are listed but left alone. |
| Generated files | Removes `*.log` files (from `Tee-Object` in folder 15) and `artifacts/` folders (from `dotnet publish` or `dotnet pack`). |
| NuGet cache | Removes folder 16's tools (`MiddleEarth.Palantir*`) from the NuGet cache, so the next `dnx` downloads them again. The old approval prompt in folder 16 only appears for tools that aren't cached. |
| Rebuild | Rebuilds the restored steps and, if needed, `libs/Palantir.dll` and folder 16's packages in `nupkg/`, so nothing compiles on stage. |
| Session variables | Clears `RING_BEARER`, `DESTINATION`, `QUEST`, `FORCE_COLOR`, `NO_COLOR`, `DOTNET_SYSTEM_CONSOLE_ALLOW_ANSI_COLOR_REDIRECTION`, `DOTNET_CLI_ENABLEAOT` and `DOTNET_LAUNCH_PROFILE`. |
| Console encoding | Switches the console to UTF-8 if it isn't already, so the Dumpify tables look the same on every run (see [Use a UTF-8 console](#output-dump-with-dumpify)). |

Notes:

- Restoring needs the demo files to be **committed**; until then the script warns and skips that part.
- Run it **in the terminal you present from** (`./reset.ps1`), so the variables are cleared in that session and the console encoding is set there. `pwsh -File reset.ps1` runs in a separate process and can't clear your session's variables.

## Suggested plan for 40-45 minutes

Story: **C# 15 makes everyday code nicer; .NET 11 turns C# into a first-class scripting language.**

| Time | Folder | Topic | Area |
| --- | --- | --- | --- |
| 0:00 | | Intro: .NET 11 and C# 15 at a glance | |
| 0:03 | [00](00%20-%20Collection%20Expression%20Arguments/README.md) | Collection expression arguments `[with(...), ...]` | C# 15 |
| 0:10 | [01](01%20-%20Extension%20Indexers/README.md) | Extension indexers | C# 15 |
| 0:16 | [02](02%20-%20File-based%20Apps%20-%20Include/README.md) | File-based apps: `#:include`, DLLs, `#:ref`, `dotnet format`, fast launch | SDK |
| 0:24 | [03](03%20-%20File-based%20Apps%20-%20Directives/README.md) | Quoted `#:property` values and item metadata (`Aliases=`, `ExcludeAssets=`) | SDK |
| 0:29 | [04](04%20-%20File-based%20Apps%20-%20dotnet%20run%20-e/README.md) | `dotnet run -e` | SDK |
| 0:32 | [05](05%20-%20Process%20Run%20and%20Capture/README.md) | `Process` run-and-capture helpers, ending with a C# "script" | Libraries |
| 0:39 | | Wrap-up: what else is in the box (bonus list below), Q&A | |

That leaves about 3 to 6 minutes of buffer. Every core folder has a **Short** path in its README, so if you're running late, switch to the short paths; if you're early, pull in bonus folders.

## All folders

| # | Folder | Area | Core/Bonus | Short | Full |
| --- | --- | --- | --- | --- | --- |
| 00 | [Collection Expression Arguments](00%20-%20Collection%20Expression%20Arguments/README.md) | C# 15 | Core | 4 min | 11 min |
| 01 | [Extension Indexers](01%20-%20Extension%20Indexers/README.md) | C# 15 | Core | 3 min | 9 min |
| 02 | [File-based Apps - Include](02%20-%20File-based%20Apps%20-%20Include/README.md) | SDK | Core | 5 min | 11 min |
| 03 | [File-based Apps - Directives](03%20-%20File-based%20Apps%20-%20Directives/README.md) | SDK | Core | 3 min | 7 min |
| 04 | [File-based Apps - dotnet run -e](04%20-%20File-based%20Apps%20-%20dotnet%20run%20-e/README.md) | SDK | Core | 2 min | 6 min |
| 05 | [Process Run and Capture](05%20-%20Process%20Run%20and%20Capture/README.md) | Libraries | Core | 4 min | 9 min |
| 06 | [Union Types](06%20-%20Union%20Types/README.md) | C# 15 | Bonus | 3 min | 7 min |
| 07 | [Closed Hierarchies](07%20-%20Closed%20Hierarchies/README.md) | C# 15 | Bonus | 3 min | 6 min |
| 08 | [Labeled break and continue](08%20-%20Labeled%20break%20and%20continue/README.md) | C# 15 | Bonus | 2 min | 4 min |
| 09 | [Static Interface Members on Older Runtimes](09%20-%20Static%20Interface%20Members%20on%20Older%20Runtimes/README.md) | C# 15 | Bonus | 2 min | 3 min |
| 10 | [Memory Safety Preview](10%20-%20Memory%20Safety%20Preview/README.md) | C# 15 (preview) | Bonus | 3 min | 5 min |
| 11 | [Runtime Async](11%20-%20Runtime%20Async/README.md) | Runtime | Bonus | 3 min | 3 min |
| 12 | [LINQ Joins](12%20-%20LINQ%20Joins/README.md) | Libraries | Bonus | 2 min | 4 min |
| 13 | [Random and EqualityComparer](13%20-%20Random%20and%20EqualityComparer/README.md) | Libraries | Bonus | 2 min | 4 min |
| 14 | [System.Text.Json](14%20-%20System.Text.Json/README.md) | Libraries | Bonus | 3 min | 5 min |
| 15 | [Console FORCE_COLOR](15%20-%20Console%20FORCE_COLOR/README.md) | Libraries | Bonus | 2 min | 2 min |
| 16 | [dnx and .NET Tools](16%20-%20dnx%20and%20.NET%20Tools/README.md) | SDK | Bonus | 3 min | 9 min |

Good bonus picks by remaining time: **2-3 minutes:** 08 (labeled break) or 11 (runtime async stack traces). **3 minutes:** 16's short path (`dnx` without the approval prompt and without `global.json` surprises, the AI-agent angle). **5 minutes:** 06 (unions, the headline C# 15 feature) plus 07 (closed hierarchies). Folder 15 pairs naturally with 04 (`dotnet run -e FORCE_COLOR=1`), and folder 16 with 02 (a file-based app packed as a tool, and the Native AOT CLI again).

## Troubleshooting

- **Something is left over from a previous run** (port 5050 already in use, a `ping` still scrolling, a step still waiting for Enter, a file you edited live): `./reset.ps1`.
- **A step suddenly rebuilds or behaves oddly:** file-based app builds are cached under `%TEMP%/dotnet/runfile`. Use `dotnet run --no-cache "<file>"`, or `dotnet clean file-based-apps` to clear the cache.
- **`03 - Include DLL - 00.cs` can't find `libs/Palantir.dll`:** run `dotnet build lib/Palantir.cs -o libs` in folder 02, or `./prewarm.ps1`.
- **Unexpected warnings on stage:** run `./prewarm.ps1`; it fails on any step that warns without `- warning` in its name.
- **A `.csproj` in the current directory:** `dotnet run file.cs` would run that project instead. Stay in the demo folder (the only projects here, `Men/Men.csproj` and `Palantir.Mcp/Palantir.Mcp.csproj`, live in sub-folders), or use `dotnet run --file file.cs`.
- **`dotnet new mcpserver` says templates are conflicting:** an older template package also defines `mcpserver`, for example `Microsoft.Extensions.AI.Templates` 9.x. Update it with `dotnet new install Microsoft.Extensions.AI.Templates@11.1.0-preview.3.26607.12` (11.x no longer contains `mcpserver`), or uninstall it with `dotnet new uninstall Microsoft.Extensions.AI.Templates`.
