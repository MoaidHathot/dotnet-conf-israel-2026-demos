# What's new in .NET 11 and C# 15

.NET Conf Israel 2026, Moaid Hathot.

## Abstract

C# 15 keeps polishing the code we write every day: collection expressions can finally pass a comparer or a capacity, extension members get indexers, and a few long-standing papercuts disappear. .NET 11 goes further and turns C# into a genuinely pleasant scripting language: file-based apps can now span multiple files, reference DLLs and other file-based libraries, carry real MSBuild metadata, receive environment variables from the command line, launch in a couple hundred milliseconds, and shell out to other processes in a single line.

In this demo-driven session we walk through the most useful new features of C# 15 and .NET 11, one small runnable step at a time.

## Demos

All demos are file-based apps. Start with [demo/README.md](demo/README.md): prerequisites, how to run, the 40-45 minute plan, and an index of every demo folder.

| Core (planned) | Bonus (if time allows) |
| --- | --- |
| C# 15 collection expression arguments | C# 15 union types |
| C# 15 extension indexers | C# 15 closed hierarchies |
| File-based apps: `#:include`, DLLs, `#:ref`, `dotnet format`, fast launch | C# 15 labeled `break`/`continue` |
| File-based apps: quoted `#:property` values, item metadata | C# 15 static interface members on older runtimes |
| `dotnet run -e` | C# 15 memory safety (preview) |
| `Process` run-and-capture helpers | Runtime async, LINQ joins, generic `Random`, `EqualityComparer<T>.Create`, System.Text.Json, `FORCE_COLOR` |
| | `dnx` and .NET tools: no approval prompt, independent of `global.json`, faster tool dispatch, the MCP server template in the SDK |

## Resources

- [What's new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15)
- [What's new in .NET 11](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/overview): [runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/runtime), [libraries](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/libraries), [SDK](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk)
- [File-based apps](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps)
- [Download .NET 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- [C# language feature status](https://github.com/dotnet/roslyn/blob/main/docs/Language%20Feature%20Status.md)
