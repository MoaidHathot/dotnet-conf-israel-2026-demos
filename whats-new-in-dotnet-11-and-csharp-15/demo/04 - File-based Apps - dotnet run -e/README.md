# 04 - File-based Apps: `dotnet run -e` (.NET 11 SDK)

> Set environment variables for a single run, the same way in every shell, without touching your shell session or your launch profiles.

## The feature in one minute

- `dotnet run -e KEY=VALUE` (long form `--environment`) sets an environment variable in the **launched app**. Repeat `-e` for more variables.
- It works the same in PowerShell, cmd and bash. Compare `RING_BEARER=Frodo dotnet run` (bash only) or `$env:RING_BEARER='Frodo'` (PowerShell, and it leaks into the rest of the session; `../reset.ps1` clears it).
- **Precedence**, lowest to highest: ambient environment, `[env:KEY=VALUE]` directives, values the launch profile generates (`DOTNET_LAUNCH_PROFILE`, `ASPNETCORE_URLS`), the profile's `environmentVariables`, and then `-e`, which wins.
- It applies to the **launched app only**, not to the `dotnet run` process. So MSBuild properties such as `$(RING_BEARER)` in a `#:property` don't see it.
- File-based apps get launch profiles from a flat `<app name>.run.json` file next to the `.cs` file.

### What's actually new in .NET 11? (be accurate on stage)

The `-e|--environment` option itself shipped in **SDK 9.0.200**, so some people in the room may already use it. The .NET 11 release notes highlight it because the values now **also flow into MSBuild** as `@(RuntimeEnvironmentVariable)` items for projects that declare the `RuntimeEnvironmentVariableSupport` project capability. The iOS and Android workloads declare it, so `dotnet run`/`dotnet watch` can push those variables to a device or emulator ([dotnet/sdk#52664](https://github.com/dotnet/sdk/pull/52664)). For console and web apps nothing changes; it's simply a great habit to adopt.

Two small related .NET 11 changes, both shown in step `01`:

- The `Using launch settings from ...` notice now goes to **stderr**, so `dotnet run app.cs > output.txt` captures only your app's output.
- `dotnet run` expands **MSBuild properties** such as `$(AssemblyName)` in a launch profile's `commandLineArgs`.

## Links

- What's new in the .NET 11 SDK: [Pass environment variables with dotnet run](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#pass-environment-variables-with-dotnet-run), [Launch settings notice moved to stderr](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#launch-settings-notice-moved-to-stderr), [MSBuild properties in launch-profile arguments](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk#msbuild-properties-in-launch-profile-arguments)
- `dotnet run` docs: [`-e|--environment`](https://learn.microsoft.com/dotnet/core/tools/dotnet-run#options), [Environment variables and precedence](https://learn.microsoft.com/dotnet/core/tools/dotnet-run#environment-variables), [Launch profiles](https://learn.microsoft.com/dotnet/core/tools/dotnet-run#launch-profiles)
- File-based apps: [Launch profiles](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps#launch-profiles)
- Pull request: [dotnet/sdk#52664: `dotnet run -e FOO=BAR` passes `@(RuntimeEnvironmentVariable)`](https://github.com/dotnet/sdk/pull/52664)
- Release notes: [.NET 11 Preview 3 SDK](https://github.com/dotnet/core/blob/main/release-notes/11.0/preview/preview3/sdk.md)

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-00` | ~2 min |
| Medium | Short + `01-00` | ~4 min |
| Full | Everything | ~6 min |

## Steps

### `00 - Environment - 00.cs`

**Shows:** An app that dumps `RING_BEARER` and `DESTINATION`. An unset variable shows as `null`.

```powershell
dotnet run "00 - Environment - 00.cs"
dotnet run -e RING_BEARER=Frodo -e "DESTINATION=Mount Doom" "00 - Environment - 00.cs"
dotnet run --environment RING_BEARER=Sam "00 - Environment - 00.cs"
```

**Output (second command):**

```text
        Anonymous Type
╭─────────────┬──────────────╮
│ Name        │ Value        │
├─────────────┼──────────────┤
│ RingBearer  │ "Frodo"      │
│ Destination │ "Mount Doom" │
╰─────────────┴──────────────╯
```

The first command shows `null` for both, the third `"Sam"` and `null`.

**Say:** "Run the first command again afterwards: nothing leaked into my shell. Same command line in PowerShell, cmd, bash and CI YAML."

### `01 - Launch profile - 00.cs` + `01 - Launch profile - 00.run.json`

**Shows:** A flat launch-settings file for a file-based app, with two profiles: `Shire` (Bilbo to Rivendell) and `Mordor` (Frodo to Mount Doom, plus `"commandLineArgs": "--built-for $(TargetFramework)"`).

```powershell
dotnet run "01 - Launch profile - 00.cs"                                  # first profile: Shire
dotnet run -lp Mordor "01 - Launch profile - 00.cs"                       # pick a profile
dotnet run -lp Mordor -e RING_BEARER=Gollum "01 - Launch profile - 00.cs" # -e beats the profile
dotnet run --no-launch-profile "01 - Launch profile - 00.cs"               # ignore the profile
dotnet run "01 - Launch profile - 00.cs" 2>$null                          # the 'Using launch settings' notice is on stderr now
```

**Output (third command):**

```text
Using launch settings from ...\01 - Launch profile - 00.run.json...   <- stderr
             Anonymous Type
╭───────────────┬───────────────────────╮
│ Name          │ Value                 │
├───────────────┼───────────────────────┤
│ LaunchProfile │ "Mordor"              │
│ RingBearer    │ "Gollum"              │
│ Destination   │ "Mount Doom"          │
│ Arguments     │ ╭───┬───────────────╮ │
│               │ │ # │ string[2]     │ │
│               │ ├───┼───────────────┤ │
│               │ │ 0 │ "--built-for" │ │
│               │ │ 1 │ "net11.0"     │ │
│               │ ╰───┴───────────────╯ │
╰───────────────┴───────────────────────╯
```

With `--no-launch-profile`, every value is `null` and `Arguments` is an empty `string[0]`.

**Say:** "The profile is the team default, `-e` is my one-off override for this run. `DOTNET_LAUNCH_PROFILE` is set for you. And new in .NET 11: `$(TargetFramework)` in `commandLineArgs` is expanded from the evaluated project. Arguments you pass after `--` still win over the profile's arguments."

### `02 - Web - 00.cs` (optional)

**Shows:** The most common environment variable of all, on a file-based minimal API (`#:sdk Microsoft.NET.Sdk.Web`).

```powershell
dotnet run -e ASPNETCORE_ENVIRONMENT=Rivendell -e ASPNETCORE_URLS=http://localhost:5050 "02 - Web - 00.cs"
```

Open <http://localhost:5050>, then stop it with Ctrl+C. If you forget, the next run fails because port 5050 is taken; `../reset.ps1` stops the leftover app.

**Output:** the console shows `Now listening on: http://localhost:5050` and `Hosting environment: Rivendell`; the browser shows `Welcome to Rivendell!`

**Natural segue:** `dotnet run -e FORCE_COLOR=1 ...`, see [`15 - Console FORCE_COLOR`](../15%20-%20Console%20FORCE_COLOR/README.md).

## Q&A prep

- **Does `-e` affect the build?** No, only the launched app. Ambient variables do affect MSBuild (`$(NAME)`).
- **Does it work with projects too?** Yes, `-e` works for any `dotnet run`, not only file-based apps.
- **Where's `RuntimeEnvironmentVariable` useful for me?** Mostly for workload authors (MAUI, iOS, Android). Projects opt in with `<ProjectCapability Include="RuntimeEnvironmentVariableSupport" />`.
