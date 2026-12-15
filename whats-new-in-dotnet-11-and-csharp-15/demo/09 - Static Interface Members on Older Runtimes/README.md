# 09 - Non-virtual static interface members on older runtimes (C# 15, bonus)

> Static helper methods on interfaces, even when you target .NET Framework or `netstandard2.0`.

## The feature in one minute

- Since C# 8, interfaces can have static members, but the compiler refused them when the **target runtime** didn't support default interface implementations (.NET Framework, `netstandard2.0`).
- A **non-virtual static** member doesn't need any runtime support: it's just a static method that lives on an interface type. C# 15 allows it everywhere.
- Still requiring runtime support: instance default implementations (CS8701), `static abstract`/`static virtual` members (CS8919), and `protected`/`protected internal`/`private protected` members (CS8707).
- Typical use: multi-targeted libraries that want `IShape.Create(...)` or `IHobbit.IsOfAge(...)` style helpers on every target.

## Links

- What's new in C# 15: [Non-virtual static interface members on older runtimes](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15#non-virtual-static-interface-members-on-older-runtimes)
- Language reference: [Static interface members and runtime support](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/interface#static-interface-members-and-runtime-support)

## Prerequisites

- **Windows**, because these steps target and run on **.NET Framework 4.8**.
- The first build downloads the .NET Framework reference assemblies from NuGet (`../prewarm.ps1` does it ahead of time).

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-00`, `00-01` | ~2 min |
| Full | Everything | ~3 min |

## Steps

### `00 - net48 - 00 - CSharp 14 - error.cs` (does not compile)

**Shows:** A file-based app targeting **.NET Framework 4.8** (`#:property TargetFramework=net48`, plus `PublishAot=false`, because file-based apps default to Native AOT, which .NET Framework doesn't support), compiled as C# 14.

**Expect:** `CS9327: Feature 'static members in interfaces' is not available in C# 14.0. Please use language version 15.0 or greater.`

**Say:** "Fun fact on the side: yes, a file-based app can target .NET Framework."

### `00 - net48 - 01 - CSharp 15.cs`

**Shows:** The same file with `LangVersion=15`. It compiles and runs on .NET Framework.

**Output:**

```text
Running on .NET Framework 4.8.10011.0
Is Frodo (50) of age? True
Is Pippin (28) of age? False
```

**Note:** .NET Framework projects default to C# 7.3, which is why the steps set `LangVersion` explicitly.

### `01 - Limits - 00 - error.cs` (does not compile)

**Shows:** What still needs runtime support on .NET Framework.

**Expect:**

```text
CS8701: Target runtime doesn't support default interface implementation.          <- string Greet() => ...
CS8919: Target runtime doesn't support static abstract members in interfaces.     <- static abstract Create
CS8919: Target runtime doesn't support static abstract members in interfaces.     <- static virtual Home
CS8707: Target runtime doesn't support 'protected', 'protected internal', or 'private protected' accessibility for a member of an interface.
```
