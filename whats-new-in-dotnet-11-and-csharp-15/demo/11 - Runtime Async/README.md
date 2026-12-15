# 11 - Runtime Async (.NET 11, bonus)

> The runtime, not the compiler, now implements `async`/`await`: no generated state machines, real call stacks, less overhead.

## The feature in one minute

- With **runtime async**, the compiler stops generating a state-machine class for each `async` method. The runtime tracks suspension and resumption itself.
- Visible effects: **cleaner live stack traces** (profilers, debuggers, `new StackTrace()`), better stepping in the debugger, fewer allocations.
- The **.NET 11 runtime libraries are already compiled this way**. Your own code opts in per project: `<Features>runtime-async=on</Features>`, or `#:property Features=runtime-async=on` in a file-based app. No `EnablePreviewFeatures` needed anymore for `net11.0`.
- The old `DOTNET_RuntimeAsync` and `UNSUPPORTED_RuntimeAsync` environment variables are gone. To opt a project out of runtime async, the docs point to `<UseRuntimeAsync>false</UseRuntimeAsync>` instead.
- Works with Native AOT and ReadyToRun. Exception stack traces already looked clean before; the difference is in **live** stacks.

## Links

- What's new in the .NET 11 runtime: [Runtime Async](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/runtime#runtime-async)
- Conceptual docs: [Runtime async](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/runtime-async)

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Full | Both steps | ~3 min |

## Steps

### `00 - Stack trace - 00 - state machines.cs`

**Shows:** `JourneyAsync` -> `RivendellAsync` -> `MoriaAsync` printing `new StackTrace()`, plus a reflection count of compiler-generated `IAsyncStateMachine` types.

**Output:**

```text
13 frames:
   at Program.<<Main>$>g__MoriaAsync|0_3()
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Program.<<Main>$>g__MoriaAsync|0_3()
   at Program.<<Main>$>g__RivendellAsync|0_2()
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   ...
Compiler-generated async state machines: 4
```

### `00 - Stack trace - 01 - runtime async.cs`

**Shows:** The same code with `#:property Features=runtime-async=on`.

**Output:**

```text
5 frames:
   at Program.<<Main>$>g__MoriaAsync|0_3()
   at Program.<<Main>$>g__RivendellAsync|0_2()
   at Program.<<Main>$>g__JourneyAsync|0_1()
   at Program.<Main>$(String[] args)
   at Program.<Main>(String[] args)
Compiler-generated async state machines: 0
```

**Say:** "13 frames to 5, and the compiler-generated state machines are simply gone from the assembly."

**Note:** the methods use `await Task.CompletedTask`, which completes synchronously, so the whole chain is on the stack. After a *real* suspension, a live stack only shows the current continuation in both modes.
