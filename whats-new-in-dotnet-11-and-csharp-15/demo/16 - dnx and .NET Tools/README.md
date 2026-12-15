# 16 - `dnx` and .NET tools (.NET 11 SDK, bonus)

> `dnx` is .NET's `npx`: run a tool package without installing it. .NET 11 makes it safe to hand to scripts, CI and AI agents: no approval prompt, no `global.json` surprises, faster tool dispatch, and an MCP server template in the box.

## The feature in one minute

- **`dnx <package>`** (since .NET 10, same as `dotnet dnx` and `dotnet tool exec`) downloads a tool package into the NuGet cache and runs it. Nothing is installed: no `PATH` entry, no manifest.
- **No approval prompt.** The original .NET 10 SDK asked `Proceed? [y/n]` before downloading. Without a keyboard (agents, CI, MCP clients) it failed: `Tool package download needs confirmation`. Now running `dnx` *is* the approval. `--yes` still works, it's just hidden from `--help`.
- **`dnx` ignores `global.json`.** The `dnx` script used to call `dotnet dnx`, which fails in a repo pinned to an SDK without `dnx` (8.0, 9.0). Now it lists the installed SDKs and runs the newest one directly. `dotnet dnx` still respects `global.json`.
- **Faster tool dispatch.** The Native AOT `dotnet` CLI (on by default in .NET 11) launches global tools, local tools, `PATH` commands and app-base commands (for example `dotnet ef` or `dotnet dev-certs`) without booting the managed CLI. Microsoft measured `dotnet tool list` going from 378 to 68 ms, and `dotnet ef`/`dotnet dev-certs` from about 700 to 200-220 ms. `dnx` itself still runs NuGet in the managed CLI, so it gains much less.
- **MCP server template in the SDK.** `dotnet new mcpserver` works without installing a template package first. Options: `--transport local|remote`, `--aot`, `--self-contained` (default `true`) and `--framework net10.0|net11.0`. The project packs as a tool package with `PackageType=McpServer`, and MCP clients start it with `dnx`.

### What's actually new in .NET 11? (be accurate on stage)

`dnx` itself shipped in .NET 10. Several of these changes were also merged into the .NET 10 SDK **10.0.300** branch: the prompt removal ([#52956](https://github.com/dotnet/sdk/pull/52956)), the `dnx` script change ([#54472](https://github.com/dotnet/sdk/pull/54472), backported in [#54587](https://github.com/dotnet/sdk/pull/54587)), and most fixes under [Not demoed](#not-demoed-also-new). On the demo machine, SDK 10.0.405 already behaves like .NET 11, while 10.0.116, the original .NET 10 band, still shows the old prompt. That's why `Bree/` pins 10.0.1xx.

.NET 11 only: the Native AOT CLI by default, the bundled MCP template, serialized tool installs, custom RID matrices for tool packages, and the portable RID graph for tools.

## Links

- What's new in the .NET 11 SDK: [Other CLI improvements](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#other-cli-improvements) (prompt removal, concurrent installs), [NativeAOT entry point for the dotnet CLI](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#nativeaot-entry-point-for-the-dotnet-cli), [NETSDK1235](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#netsdk1235-custom-nuspec-with-packastool)
- Release notes: [Preview 3 SDK](https://github.com/dotnet/core/blob/main/release-notes/11.0/preview/preview3/sdk.md) (prompt, `--source`), [Preview 5 SDK](https://github.com/dotnet/core/blob/main/release-notes/11.0/preview/preview5/sdk.md) (MCP template, private feeds), [Preview 7 SDK](https://github.com/dotnet/core/blob/main/release-notes/11.0/preview/preview7/sdk.md) (AOT CLI numbers, RID matrix, portable RID graph)
- Docs: [`dotnet tool exec` and `dnx`](https://learn.microsoft.com/dotnet/core/tools/dotnet-tool-exec), [.NET tools](https://learn.microsoft.com/dotnet/core/tools/global-tools), [`global.json`](https://learn.microsoft.com/dotnet/core/tools/global-json), [Build an MCP server](https://learn.microsoft.com/dotnet/ai/quickstarts/build-mcp-server), [MCP servers in VS Code](https://code.visualstudio.com/docs/agent-customization/mcp-servers)
- Pull requests: [#52956 remove the approval prompt](https://github.com/dotnet/sdk/pull/52956), [#54472 `dnx` script uses the newest SDK](https://github.com/dotnet/sdk/pull/54472) (fixes [#51085](https://github.com/dotnet/sdk/issues/51085), an MCP server run via `dnx` in a folder pinned to an older SDK), [#54132 bundle the MCP template](https://github.com/dotnet/sdk/pull/54132)
- MCP: [C# SDK](https://github.com/modelcontextprotocol/csharp-sdk), [csharp-sdk#1836](https://github.com/modelcontextprotocol/csharp-sdk/issues/1836) (why the clients here use 2.4.1)

## Before the talk

- `../prewarm.ps1` packs `00 - Tool - 00 - palantir.cs` and `Palantir.Mcp` into `nupkg/`, the local package feed every step uses (`*.nupkg` is git-ignored). It also checks the machine and prints **stage warnings** if `Bree/` or `Moria/` pin an SDK that isn't installed, or if `dotnet new mcpserver` is ambiguous. It never runs `dnx`, so the tools stay out of the NuGet cache.
- **Run `../reset.ps1` after rehearsing.** The old approval prompt (step `01`) only appears for a tool that isn't in the NuGet cache yet, and the reset removes `MiddleEarth.Palantir*` from it.
- **Template conflict:** if `dotnet new list mcp` shows two `mcpserver` templates, an older template package is installed, for example `Microsoft.Extensions.AI.Templates` 9.x (the demo machine had 9.7.2-preview), and `dotnet new mcpserver` fails with `Unable to resolve the template, the following installed templates are conflicting`. Fix it before the talk: update the package with `dotnet new install Microsoft.Extensions.AI.Templates@11.1.0-preview.3.26607.12` (11.x only contains `aichatweb`), or uninstall it with `dotnet new uninstall Microsoft.Extensions.AI.Templates`.
- Needs a .NET SDK **10.0.1xx** (for `Bree/`) and **8.0.x** (for `Moria/`). The demo machine has 10.0.116 and 8.0.428.

## Folder layout

| Path | Role |
| --- | --- |
| `00 - Tool - 00 - palantir.cs` | The tool: a file-based app that packs as `MiddleEarth.Palantir` |
| `03 - Speed - 00 - stopwatch.cs` | Times tool commands with the Native AOT CLI on and off |
| `04 - MCP - *.cs` | MCP clients that start the MCP server with `dnx` |
| `Palantir.Mcp/` | The MCP server. Generated by `dotnet new mcpserver -n Palantir.Mcp --self-contained false`; then the sample tool was replaced by `Tools/PalantirTools.cs`, `PackageId`/`PackageVersion` were set, and `.mcp/server.json` was filled in |
| `Bree/global.json` | A repo pinned to the original .NET 10 SDK band (10.0.1xx) |
| `Moria/global.json` | A repo pinned to .NET 8 |
| `nupkg/` | The local package feed, created by `dotnet pack` (git-ignored) |

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `01`, `02` | ~3 min |
| Medium | Short + `00`, `03` | ~5 min |
| Full | Everything | ~9 min |

For the Short path, `nupkg/` already has the tool (prewarm), so start right at step `01`.

## Steps

### `00 - Tool - 00 - palantir.cs`

**Shows:** A file-based app that is also a .NET tool. File-based apps pack as tools by default; the two `#:property` directives only pick the package ID and the command name. The tool reports where it runs, which SDK `dotnet --version` picks there (using .NET 11's `Process.RunAndCaptureText`, see folder 05), and which runtime the tool itself runs on.

```powershell
dotnet run "00 - Tool - 00 - palantir.cs"             # it's an app
dotnet pack "00 - Tool - 00 - palantir.cs" -o nupkg   # ...and a tool package (prewarm already did this)
```

**Output:**

```text
                 Vision
╭───────────┬───────────────────────────╮
│ Name      │ Value                     │
├───────────┼───────────────────────────┤
│ Place     │ "16 - dnx and .NET Tools" │
│ SdkHere   │ "11.0.101"                │
│ RunningOn │ ".NET 11.0.1"             │
╰───────────┴───────────────────────────╯
```

**Say:** "Last year we got `dnx`, .NET's `npx`: run any tool package from NuGet without installing it. `nupkg` is a local folder feed, so this demo doesn't depend on the Wi-Fi. With nuget.org it's just `dnx <package>`."

**Don't run `dnx` yet:** step `01` needs the tool to not be cached.

### `01` No more approval prompt (`Bree/`)

**Shows:** `Bree/global.json` pins the original .NET 10 SDK band (10.0.1xx). There, `dotnet dnx` asks before downloading, and fails without a keyboard. `dnx` on .NET 11 just runs.

```powershell
cd Bree
dotnet --version                                          # 10.0.116
'' | dotnet dnx MiddleEarth.Palantir --source ../nupkg     # no keyboard, like an agent or a CI job
dnx MiddleEarth.Palantir --source ../nupkg                 # .NET 11
cd ..
```

**Expect (second command, SDK 10.0.1xx):** `Tool package download needs confirmation. Run in interactive mode or use the "--yes" command-line option to confirm.`

**Output (third command):**

```text
           Vision
╭───────────┬───────────────╮
│ Name      │ Value         │
├───────────┼───────────────┤
│ Place     │ "Bree"        │
│ SdkHere   │ "10.0.116"    │
│ RunningOn │ ".NET 11.0.1" │
╰───────────┴───────────────╯
```

**Say:** "Every MCP config, script and CI job had to remember `--yes`. In .NET 11, running `dnx` is the approval." Then point at `SdkHere`: "This folder still pins 10.0.116, and `dnx` ran anyway. That's the next feature."

**Interactive variant:** without the `'' |`, SDK 10.0.1xx shows `Tool package middleearth.palantir@1.0.0 will be downloaded from source ...\nupkg.` and `Proceed? [y/n] (y):`. **Press `n`**: you get `Tool package download canceled`. Enter means *yes*, and a .NET 10 SDK can't install this `net11.0` tool, so you'd get a confusing `Settings file 'DotnetToolSettings.xml' was not found in the package.`

**Watch out:** `--interactive false` doesn't simulate an agent. SDK 10.0.1xx still treats the run as interactive and prompts, then crashes when there's no console to read a key from.

### `02` `dnx` ignores `global.json` (`Moria/`)

**Shows:** `Moria/global.json` pins .NET 8, an SDK without `dnx`. `dotnet dnx` fails there; `dnx` runs the newest SDK directly.

```powershell
cd Moria
dotnet --version                                   # 8.0.428
dotnet dnx MiddleEarth.Palantir --source ../nupkg  # SDK 8 has no dnx
dnx MiddleEarth.Palantir --source ../nupkg         # works
Get-Content (Get-Command dnx).Source               # how
cd ..
```

**Expect (second command):** `Could not execute because the specified command or file was not found.`, plus a few "Possible reasons" lines.

**Output (third command):**

```text
           Vision
╭───────────┬───────────────╮
│ Name      │ Value         │
├───────────┼───────────────┤
│ Place     │ "Moria"       │
│ SdkHere   │ "8.0.428"     │
│ RunningOn │ ".NET 11.0.1" │
╰───────────┴───────────────╯
```

The script (Windows version, abridged):

```bat
for /f "tokens=1" %%i in ('"%DOTNET%" --list-sdks') do (
    set "SDK_VERSION=%%i"
)
set "SDK_PATH=%~dp0sdk\%SDK_VERSION%\dotnet.dll"
"%DOTNET%" exec "%SDK_PATH%" dnx %*
```

**Say:** "Agents and MCP clients run `dnx` wherever they happen to be, often inside a repo that pins an older SDK. The old `dnx`, a thin wrapper around `dotnet dnx`, died right here with a confusing error. Now the script takes the last line of `dotnet --list-sdks`, the newest SDK, and runs it directly. `dotnet dnx` still respects `global.json`, on purpose."

If no installed SDK matches the pin, `dotnet --version` and `dotnet dnx` fail with `The command could not be loaded`, which includes `A compatible .NET SDK was not found.` `dnx` still works, and the tool shows `SdkHere │ "none installed matches global.json"`.

### `03 - Speed - 00 - stopwatch.cs`

**Shows:** A C# script that runs each command 5 times with the Native AOT CLI (the default) and 5 times with `DOTNET_CLI_ENABLEAOT=false` (the managed CLI), and dumps the averages. It takes about 10 seconds.

```powershell
dotnet run "03 - Speed - 00 - stopwatch.cs"
```

**Output (milliseconds, measured on the demo machine; numbers vary between runs):**

| Command | NativeAotMs | ManagedMs | Speedup |
| --- | --- | --- | --- |
| `dotnet tool list --local` | 61 | 202 | 3.3x |
| `dotnet dev-certs https --check` | 109 | 249 | 2.3x |
| `dotnet dnx MiddleEarth.Palantir --source nupkg` | 468 | 585 | 1.3x |

**Say:** "The `dotnet` executable is now a Native AOT app. `dotnet tool list --local`, and launching tools, `dotnet ef`, `dotnet dev-certs`, your local and global tools, no longer boot the managed CLI first. Microsoft measured `dotnet tool list` at 378 versus 68 ms. `dnx` still needs NuGet, which is managed code, so it gains less."

**Watch out:** `dotnet tool list -g` (global tools) isn't on the Native AOT path yet: same time either way. Neither is the `dnx` script, which runs the managed CLI on purpose to get around `global.json`. Manual version of the same measurement:

```powershell
Measure-Command { dotnet tool list --local } | Select-Object TotalMilliseconds
$env:DOTNET_CLI_ENABLEAOT = 'false'
Measure-Command { dotnet tool list --local } | Select-Object TotalMilliseconds
Remove-Item Env:DOTNET_CLI_ENABLEAOT   # or ../reset.ps1
```

### `04` The MCP server template

**Shows:** The template ships with the SDK. Then open `Palantir.Mcp/`: what the template generated, plus one tool.

```powershell
dotnet new list mcp                                  # "MCP Server App", nothing to install
dotnet new mcpserver --help                          # --transport local|remote, --aot, --self-contained, --framework
dotnet new mcpserver -n Rivendell.Mcp --dry-run      # what it would create
```

**Output (third command):**

```text
File actions would have been taken:
  Create: ./.mcp/server.json
  Create: ./Program.cs
  Create: ./README.md
  Create: ./Rivendell.Mcp.csproj
  Create: ./Tools/RandomNumberTools.cs
```

**Point at, in `Palantir.Mcp/`:** `PackAsTool` and `PackageType=McpServer` in the `.csproj` (an MCP server is a .NET tool package), `.mcp/server.json` (metadata for MCP registries), and `Tools/PalantirTools.cs` with the `see` tool. The template's `README.md` shows the `mcp.json` that VS Code and Visual Studio use: `"command": "dnx"`.

**Say:** "Last year this was `dotnet new install Microsoft.McpServer.ProjectTemplates` first. Now it's in the box."

**Template defaults worth knowing:** `--self-contained` is `true`, which builds single-file packages for six RIDs, so `dotnet pack` produces one package per RID and needs every runtime pack (the restore alone took 20 seconds here). This project was generated with `--self-contained false`, so packing takes about 3 seconds. The template's `0.1.0-beta` version is a prerelease, which `dnx` doesn't find without `--prerelease` (`... is not found in NuGet feeds`), so the project uses `1.0.0`.

### `04 - MCP - 00 - client.cs`

**Shows:** An MCP client in a dozen lines: it starts the server with `dnx MiddleEarth.Palantir.Mcp --source nupkg`, lists its tools and calls `see`. That's what an AI agent's host does with an `mcp.json` entry.

**Output:**

```text
                               Anonymous Type[1]
╭───┬───────┬──────────────────────────────────────────────────────────────────╮
│ # │ Name  │ Description                                                      │
├───┼───────┼──────────────────────────────────────────────────────────────────┤
│ 0 │ "see" │ "Looks through the palantir at a place in Middle-earth and       │
│   │       │ describes what it shows."                                        │
╰───┴───────┴──────────────────────────────────────────────────────────────────╯

"A great Eye, lidless, wreathed in flame."
```

**Say:** "This is why the two `dnx` changes matter for agents: a prompt would block the protocol on stdin, and a pinned `global.json` would kill the server before it starts."

**Note:** the clients use ModelContextProtocol **2.4.1**. With the template's 2.1.0, every client dispose waited the full 5-second `ShutdownTimeout` because the client never closed the server's stdin ([csharp-sdk#1836](https://github.com/modelcontextprotocol/csharp-sdk/issues/1836), fixed in 2.3.0). The server keeps the template's 2.1.0; the bug is client-side.

### `04 - MCP - 01 - Moria.cs`

**Shows:** One more line, `WorkingDirectory = "Moria"`: the server starts inside the .NET 8 repo, like an agent working in a repo that pins an old SDK. Same output.

**Optional live edit, the old `dnx`:** change `Command = "dnx"` to `Command = "dotnet"` and add `"dnx"` as the first argument. The client fails with `ClientTransportClosedException: MCP server process exited unexpectedly (exit code: 1)` and the server's stderr: `Could not execute because the specified command or file was not found.` Then `../reset.ps1`.

## Not demoed, also new

- `dnx` and `dotnet tool exec` keep the NuGet configuration, and so the credentials, for authenticated private feeds ([#53322](https://github.com/dotnet/sdk/pull/53322)).
- Concurrent `dotnet tool install`, `update` and `uninstall` no longer race: file locks per package ([#51834](https://github.com/dotnet/sdk/pull/51834), .NET 11 only).
- `dotnet tool install --source` is respected for global and local tools ([#52787](https://github.com/dotnet/sdk/pull/52787)).
- `dnx` works when the tool is listed in `dotnet-tools.json` but not restored yet ([#53361](https://github.com/dotnet/sdk/pull/53361)).
- Native AOT tool packages: authors can implement a `ComputeToolPackageRuntimeIdentifiersToPack` target to declare which RIDs their toolchain can build, for example [AotAnywhere](https://github.com/StuDevLabs/AotAnywhere). The default matrix: Windows x64 packs `win-x64` and `win-arm64`, macOS packs `osx-x64` and `osx-arm64`, other hosts pack only themselves ([#55250](https://github.com/dotnet/sdk/pull/55250)).
- Tool install and restore resolve RIDs against the portable RID graph, a breaking change for distributions only known to the legacy graph ([#55046](https://github.com/dotnet/sdk/pull/55046)).
- `NETSDK1235` warns when `PackAsTool=true` is combined with a custom `.nuspec`.

## Q&A prep

- **`dnx`, `dotnet dnx`, `dotnet tool exec`?** The same command. Only the `dnx` script picks the newest SDK; the other two go through `global.json`.
- **Where does the tool go?** Into the NuGet global packages folder (`~/.nuget/packages/middleearth.palantir/1.0.0`). Nothing is added to `PATH` or to a manifest.
- **Which version runs?** A pinned one with `dnx MiddleEarth.Palantir@1.0.0`, or the version in a local `dotnet-tools.json` if the tool is listed there. Without a version, `dnx` looks in the NuGet cache first and gives the feeds only 100 ms to offer something newer, so a cached version usually wins ([dotnet/sdk#57477](https://github.com/dotnet/sdk/issues/57477)). Prereleases need `--prerelease`.
- **I re-packed the tool, but `dnx` runs the old one?** It's cached, see the previous answer. Run `../reset.ps1`, or pack a new version and ask for it explicitly: `dnx MiddleEarth.Palantir@1.0.1 --source nupkg`.
- **Why `MiddleEarth.Palantir` and not just `palantir`?** Package IDs are global. While building this demo, `dnx palantir --source nupkg` ran someone else's `palantir` 2.0.1 from the NuGet cache instead of the local 1.0.0, for the reason above.
- **Exit codes in CI (Windows)?** The `dnx` script exits with 0 even when the tool fails (tested with a tool that returns 3), while `dotnet dnx` passes the tool's exit code through. In scripts, prefer `dotnet dnx`. Both exit with 0 when the package isn't found (`... is not found in NuGet feeds`), and so does .NET 10.
- **Starting `dnx` from your own code on Windows?** Use `cmd /c dnx ...`, which is what the MCP SDK does. With `Process.Start("dnx.cmd")`, cmd.exe resolves the script's `%~dp0` to the current directory, so the script prints an error about a missing `dotnet.exe`, and still exits with 0.
- **Runtime-specific and Native AOT tools?** Supported since .NET 10: a tool package can be RID-specific, self-contained, or Native AOT compiled. The MCP template's defaults (self-contained, single file, six RIDs) are an example.
