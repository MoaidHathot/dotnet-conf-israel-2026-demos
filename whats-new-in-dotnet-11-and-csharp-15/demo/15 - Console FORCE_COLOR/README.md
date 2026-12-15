# 15 - Console `FORCE_COLOR` (.NET 11, bonus)

> Keep your colors when you pipe output to `tee`, a log file or a CI viewer.

## The feature in one minute

- .NET already honored [`NO_COLOR`](https://no-color.org/). .NET 11 adds [`FORCE_COLOR`](https://force-color.org/): any **non-empty** value forces ANSI color codes even when output is redirected.
- `FORCE_COLOR` wins over `NO_COLOR`. The older `DOTNET_SYSTEM_CONSOLE_ALLOW_ANSI_COLOR_REDIRECTION` is treated as an alias (and now also accepts any non-empty value).
- **Where it applies:**
  - `Microsoft.Extensions.Logging.Console` on **every OS**, including Windows: step `00`.
  - `System.Console` colors (`Console.ForegroundColor`) on **Linux and macOS**, where they're emitted as ANSI escape codes: step `01`. On Windows, `Console.ForegroundColor` uses Win32 console APIs, so redirected output stays plain (tracked in [dotnet/runtime#68340](https://github.com/dotnet/runtime/issues/68340)).
- Motivation: `dotnet watch` redirects its child processes' output but still wants color.
- Natural combo with the previous topic: `dotnet run -e FORCE_COLOR=1 ...`

## Links

- What's new in .NET 11 libraries: [Console FORCE_COLOR support](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/libraries#console-force_color-support)
- Standard: [force-color.org](https://force-color.org/), [no-color.org](https://no-color.org/)
- Implementation: [dotnet/runtime#124492](https://github.com/dotnet/runtime/pull/124492), motivation in [dotnet/runtime#124091](https://github.com/dotnet/runtime/issues/124091)

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Full | Both steps | ~2 min |

## Steps

### `00 - Logger - 00.cs` (works on Windows)

**Shows:** The console logger (`Microsoft.Extensions.Logging.Console`) writing info, warning and error.

```powershell
dotnet run "00 - Logger - 00.cs"                                      # colors (a terminal)
dotnet run "00 - Logger - 00.cs" | Tee-Object -FilePath mordor.log    # piped: no colors
dotnet run -e FORCE_COLOR=1 "00 - Logger - 00.cs" | Tee-Object -FilePath mordor.log   # piped, colors kept
Get-Content mordor.log                                                # the escape codes are in the file
dotnet run -e FORCE_COLOR=1 -e NO_COLOR=1 "00 - Logger - 00.cs" | Tee-Object -FilePath mordor.log   # FORCE_COLOR wins
../reset.ps1                                                          # removes mordor.log (and any session variables you set)
```

Bash equivalent: `FORCE_COLOR=1 dotnet run "00 - Logger - 00.cs" | tee mordor.log`

**Verified:** piped output contains no escape codes; with `FORCE_COLOR=1` it contains them (`ESC[32minfo`, `ESC[1mESC[33mwarn`, ...).

### `01 - Console colors - 00.cs` (Linux/macOS)

**Shows:** Plain `Console.ForegroundColor`. On Linux/macOS (or WSL):

```bash
dotnet run "01 - Console colors - 00.cs" | cat                 # no colors
FORCE_COLOR=1 dotnet run "01 - Console colors - 00.cs" | cat   # colors
```

On Windows, the piped output stays plain even with `FORCE_COLOR` (verified). The Linux/macOS behavior above wasn't verified on the Windows demo machine; it follows from the runtime implementation (`ConsolePal.Unix` emits colors through `ConsoleUtils.EmitAnsiColorCodes`, which honors `FORCE_COLOR`). Try it in WSL or a container before relying on it on stage.
