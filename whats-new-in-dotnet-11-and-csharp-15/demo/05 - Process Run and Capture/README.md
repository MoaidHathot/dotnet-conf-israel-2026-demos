# 05 - Process: run-and-capture helpers (.NET 11 libraries)

> Shelling out from C# used to take 15 lines and a lecture about deadlocks. In .NET 11 it's one line. Together with file-based apps, C# is now a genuinely nice scripting language.

## The feature in one minute

| API | What it does |
| --- | --- |
| `Process.Run(fileName, arguments, silent, timeout)` / `RunAsync(..., cancellationToken)` | Run a process, **inherit the console**, return a `ProcessExitStatus` |
| `Process.RunAndCaptureText(fileName, arguments, timeout)` / `RunAndCaptureTextAsync(..., cancellationToken)` | Run and capture stdout **and** stderr: `ProcessTextOutput { StandardOutput, StandardError, ExitStatus, ProcessId }` |
| `process.ReadAllText(timeout)` / `ReadAllTextAsync(...)` | Read both streams of a started process: `(string StandardOutput, string StandardError)` |
| `process.ReadAllBytes(timeout)` / `ReadAllBytesAsync(...)` | Same for bytes |
| `process.ReadAllLines(timeout)` / `ReadAllLinesAsync(cancellationToken)` | Stream lines as they arrive: `ProcessOutputLine { Content, StandardError }` |
| `Process.StartAndForget(fileName, arguments)` | Fire and forget, returns the PID |
| `Process.TryGetProcessById(pid, out process)` | No more exception when the process is gone |
| `ProcessStartInfo.KillOnParentExit` (Windows) | The child dies with its parent |
| `ProcessStartInfo.StartDetached`, `StartSuspended` + `SafeHandle.Resume()`, `InheritedHandles`, `StandardInput/Output/ErrorHandle` | Finer control over how children start and which handles they get |
| `process.Signal(PosixSignal)`, `WaitForExitStatus()`, `TryWaitForExitStatus(...)`, `WaitForExitStatusAsync(...)` | Signals and exit status, including "killed by a signal" |

`ProcessExitStatus` has `ExitCode`, `Canceled` and `Signal`.

## Links

- What's new in .NET 11 libraries: [Process API expansion](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/libraries#process-api-expansion)
- API docs: [Process.Run](https://learn.microsoft.com/dotnet/api/system.diagnostics.process.run), [Process.RunAndCaptureTextAsync](https://learn.microsoft.com/dotnet/api/system.diagnostics.process.runandcapturetextasync), [Process.ReadAllLinesAsync](https://learn.microsoft.com/dotnet/api/system.diagnostics.process.readalllinesasync), [Process.StartAndForget](https://learn.microsoft.com/dotnet/api/system.diagnostics.process.startandforget), [ProcessStartInfo.KillOnParentExit](https://learn.microsoft.com/dotnet/api/system.diagnostics.processstartinfo.killonparentexit), [ProcessExitStatus](https://learn.microsoft.com/dotnet/api/system.diagnostics.processexitstatus), [ProcessOutputLine](https://learn.microsoft.com/dotnet/api/system.diagnostics.processoutputline)

## Prerequisites

- `git` on the `PATH`, and run the steps from inside this repository (they query this repo).
- `ping` (Windows or Unix syntax is picked automatically).
- `05 - KillOnParentExit - 00.cs` is Windows-only.

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-00`, `01-00`, `02-00`, `06-00` | ~4 min |
| Medium | Short + `01-01`, `02-01`, `03-01` | ~6 min |
| Full | Everything | ~9 min |

## Steps

### `00 - Before - 00.cs`

**Shows:** The classic dance: `ProcessStartInfo`, `RedirectStandardOutput`/`RedirectStandardError`, `UseShellExecute = false`, start reading **both** streams before waiting, `WaitForExitAsync`, then `ExitCode`.

**Say:** "Read stdout to the end and *then* stderr, and one day the child fills the stderr pipe buffer and both processes wait for each other forever. Everybody wrote a helper for this. Everybody's helper was slightly different."

**Output (depends on the repo state):**

```text
               Anonymous Type
╭────────────────┬─────────────────────────╮
│ Name           │ Value                   │
├────────────────┼─────────────────────────┤
│ ExitCode       │ 0                       │
│ StandardOutput │ "bdfdbdc Initial commit │
│                │ "                       │
│ StandardError  │ ""                      │
╰────────────────┴─────────────────────────╯
```

`StandardOutput` holds up to 5 commits, one per line. The closing quote sits on its own line because git's output ends with a newline.

### `01 - Run - 00.cs`

**Shows:** `Process.Run("git", ["--no-pager", "log", "--oneline", "-5"])`. The child inherits the console, so its output appears directly, and we get a `ProcessExitStatus` back.

**Say:** "`--no-pager` matters here: with a real console attached, git would happily open `less` in the middle of my demo."

**Output:**

```text
bdfdbdc Initial commit          <- written by git itself, straight to our console
 ProcessExitStatus
╭──────────┬───────╮
│ Name     │ Value │
├──────────┼───────┤
│ ExitCode │ 0     │
│ Signal   │ null  │
│ Canceled │ False │
╰──────────┴───────╯
```

### `01 - Run - 01 - silent and timeout.cs`

**Shows:** `silent: true` (output discarded), and `timeout: TimeSpan.FromSeconds(2)` on a 10-second `ping`.

**Output:** two `ProcessExitStatus` tables. The one labeled `silent` has `ExitCode 0`, `Canceled False`; the one labeled `timeout`:

```text
 ProcessExitStatus
╭──────────┬───────╮
│ Name     │ Value │
├──────────┼───────┤
│ ExitCode │ -1    │
│ Signal   │ null  │
│ Canceled │ True  │
╰──────────┴───────╯
      timeout
```

**Say:** "A timeout doesn't throw. The process is killed, and the status tells you it was canceled."

### `02 - RunAndCaptureText - 00.cs`

**Shows:** `await Process.RunAndCaptureTextAsync("git", [...])`, one line that returns stdout, stderr, the exit status and the PID.

**Output:**

```text
             ProcessTextOutput
╭────────────────┬─────────────────────────╮
│ Name           │ Value                   │
├────────────────┼─────────────────────────┤
│ ExitStatus     │  ProcessExitStatus      │
│                │ ╭──────────┬───────╮    │
│                │ │ Name     │ Value │    │
│                │ ├──────────┼───────┤    │
│                │ │ ExitCode │ 0     │    │
│                │ │ Signal   │ null  │    │
│                │ │ Canceled │ False │    │
│                │ ╰──────────┴───────╯    │
│ StandardOutput │ "bdfdbdc Initial commit │
│                │ "                       │
│ StandardError  │ ""                      │
│ ProcessId      │ 11932                   │
╰────────────────┴─────────────────────────╯
```

**Point at:** the whole result type in one picture: the exit status, both streams and the PID.

### `02 - RunAndCaptureText - 01 - errors.cs`

**Shows:** The synchronous `Process.RunAndCaptureText` with a failing command, `git switch mount-doom`.

**Output:** the same `ProcessTextOutput` shape, with `ExitCode │ 128`, `StandardOutput │ ""` and `StandardError │ "fatal: invalid reference: mount-doom"`.

### `03 - Read - 00 - ReadAllText.cs`

**Shows:** The instance API on a process you started yourself: `var (standardOutput, standardError) = process.ReadAllText(timeout: ...)`. `git rev-parse --abbrev-ref HEAD mount-doom` writes to both streams.

**Output:**

```text
                                 Anonymous Type
╭────────────────┬─────────────────────────────────────────────────────────────╮
│ Name           │ Value                                                       │
├────────────────┼─────────────────────────────────────────────────────────────┤
│ standardOutput │ "main                                                       │
│                │ mount-doom                                                  │
│                │ "                                                           │
│ standardError  │ "fatal: ambiguous argument 'mount-doom': unknown revision   │
│                │ or path not in the working tree.                            │
│                │ Use '--' to separate paths from revisions, like this:       │
│                │ 'git <command> [<revision>...] -- [<file>...]'              │
│                │ "                                                           │
╰────────────────┴─────────────────────────────────────────────────────────────╯
```

### `03 - Read - 01 - ReadAllLinesAsync.cs`

**Shows:** `await foreach (ProcessOutputLine line in process.ReadAllLinesAsync())`. A `ping` streams lines **as they arrive** (watch the timestamps). Then a git command's lines are collected with `ToListAsync()` and dumped: every line knows whether it came from stderr, no string parsing needed.

**Output (abridged):**

```text
[00:17:27] [OUT] Reply from 127.0.0.1: bytes=32 time<1ms TTL=128
[00:17:28] [OUT] Reply from 127.0.0.1: bytes=32 time<1ms TTL=128
...
                            List<ProcessOutputLine>
╭───┬──────────────────────────────────────────────────────────┬───────────────╮
│ # │ Content                                                  │ StandardError │
├───┼──────────────────────────────────────────────────────────┼───────────────┤
│ 0 │ "fatal: ambiguous argument 'mount-doom': unknown         │ True          │
│   │ revision or path not in the working tree."               │               │
│ 1 │ "main"                                                   │ False         │
│ 2 │ "Use '--' to separate paths from revisions, like this:"  │ True          │
│ 3 │ "'git <command> [<revision>...] -- [<file>...]'"         │ True          │
│ 4 │ "mount-doom"                                             │ False         │
╰───┴──────────────────────────────────────────────────────────┴───────────────╯
```

**Point at:** the rows are in arrival order, so stdout and stderr interleave. The exact order can change from run to run.

### `04 - StartAndForget - 00.cs`

**Shows:** `Process.StartAndForget("ping", ...)` returns a PID; `Process.TryGetProcessById` finds it (and the demo kills it), and returns `false` instead of throwing for a PID that doesn't exist.

**Output:**

```text
Lit a beacon and walked away: PID 39308
Still burning: PING, started at 00:17:31
Is PID 999999 alive? False
```

**Note:** a fire-and-forget child is detached from our console, so its output never shows up in ours.

### `05 - KillOnParentExit - 00.cs` (Windows, interactive)

**Shows:** `KillOnParentExit = true` on an endless `ping -t`: "The beacons are lit! Gondor calls for aid!" Ping replies scroll; press **Enter** and the app exits, and the beacons go out with it.

**Optional live edit:** set `KillOnParentExit = false`, run again, press Enter: the pings **keep scrolling** after the app exited (an orphan). Clean up with `../reset.ps1`, which stops the orphan and restores the file.

### `06 - Script - 00 - council report.cs`

**Shows:** The finale. A shebang script that runs five commands **in parallel** with `RunAndCaptureTextAsync` and dumps a report. This is file-based apps (`dotnet run`, shebang) plus the Process helpers.

**Output (depends on the repo state):**

```text
                  Anonymous Type
╭────────────────┬────────────────────────────────╮
│ Name           │ Value                          │
├────────────────┼────────────────────────────────┤
│ Branch         │ "main"                         │
│ Commits        │ "1"                            │
│ LastCommit     │ "Initial commit (3 hours ago)" │
│ PendingChanges │ 3                              │
│ DotNetSdk      │ "11.0.101"                     │
╰────────────────┴────────────────────────────────╯
     The Council of Elrond - repository report
```

**Say:** "That's a bash script I'd have written a year ago. Now it's C#: typed, debuggable, and it runs on every OS. On Linux and macOS, `chmod +x` and run it directly."

## Q&A prep

- **Does `RunAndCaptureText` deadlock on huge output?** No, both streams are drained concurrently. Verified: a child that writes 2,000,000 chars to stderr *before* writing 2,000,000 chars to stdout completes in under half a second.
- **How do I pass a working directory or environment variables?** Use the `ProcessStartInfo` overloads, and set **both** `RedirectStandardOutput = true` and `RedirectStandardError = true`, otherwise you get `InvalidOperationException: RedirectStandardOutput and RedirectStandardError must both be set to true when calling Process.RunAndCaptureTextAsync with a ProcessStartInfo.`
- **POSIX signals?** `process.Signal(PosixSignal.SIGTERM)` on Linux/macOS, then `WaitForExitStatusAsync()` tells you whether it exited or was terminated by a signal.
- **`ToString()` on the results?** `ProcessExitStatus` and `ProcessTextOutput` don't override it, so print the properties, or `.Dump()` the whole result like these demos do.
