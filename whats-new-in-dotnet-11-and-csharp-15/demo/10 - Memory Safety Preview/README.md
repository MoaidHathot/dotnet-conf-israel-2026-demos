# 10 - Memory Safety (C# 15 preview, bonus)

> The first step of a multi-release effort: `unsafe` should mark the operations that actually touch unmanaged memory, and the obligation to audit them should flow to the callers.

## The feature in one minute

Two independent opt-ins, both preview:

1. **`LangVersion=preview`** enables the new syntax and the **pointer relaxations**. These no longer need an `unsafe` context:
   - declaring a pointer type and taking an address (`int* p = &x;`),
   - `fixed` (pinning),
   - converting `stackalloc` to a pointer,
   - `sizeof` of any unmanaged type.

   What *accesses* memory still needs `unsafe`: dereference `*p`, `p->member`, `p[i]`, and function pointer calls (CS9360).
2. **`Features=updated-memory-safety-rules`** enables the **updated rules**:
   - `unsafe` on a member now means **requires-unsafe**: callers must call it from an `unsafe` context (CS9362).
   - `unsafe` on a member **no longer makes its body unsafe**: use an `unsafe { }` block inside (CS9360 otherwise).
   - The assembly records the choice: `[module: MemorySafetyRules(2)]`.
   - A `safe` contextual keyword marks `extern` members and explicit-layout fields as safe.

Plus a new **`unsafe(expression)`** form for places where an `unsafe` block can't appear: field initializers, constructor initializers, `catch` filters. All of this also needs `AllowUnsafeBlocks`.

File-based app opt-in:

```csharp
#:property AllowUnsafeBlocks=true
#:property LangVersion=preview
#:property Features=$(Features);updated-memory-safety-rules
```

## Links

- What's new in C# 15: [Memory safety](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15#memory-safety)
- Language reference: [The updated memory safety model (preview)](https://learn.microsoft.com/dotnet/csharp/language-reference/unsafe-code#the-updated-memory-safety-model-preview)
- Compiler options: [Enable the updated memory safety rules](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-options/language#enable-the-updated-memory-safety-rules)
- Feature specification: [Unsafe evolution](https://learn.microsoft.com/dotnet/csharp/language-reference/proposals/unsafe-evolution)
- API: [MemorySafetyRulesAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.memorysafetyrulesattribute)

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-00`, `00-01`, `01-00`, `01-01` | ~3 min |
| Full | Everything | ~5 min |

## Steps

### `00 - Pointers - 00 - CSharp 15 - error.cs` (does not compile)

**Shows:** Taking an address and declaring a pointer outside `unsafe`, with today's rules.

**Expect:** `CS0214: Pointers and fixed size buffers may only be used in an unsafe context` (3 times)

### `00 - Pointers - 01 - preview.cs`

**Shows:** Same code plus `LangVersion=preview`. Declaring and taking the address is fine; the dereference stays inside `unsafe`.

**Output:**

```text
The rings live at 0x9F03F7D82C
There were 20 rings of power
```

**Say:** "Holding an address isn't dangerous. *Reading through it* is. That's where the `unsafe` keyword should be."

### `00 - Pointers - 02 - dereference - error.cs` (does not compile)

**Shows:** `*pointer` outside `unsafe`.

**Expect:** `CS9360: This operation may only be used in an unsafe context`

### `01 - Requires unsafe - 00 - caller - error.cs` (does not compile)

**Shows:** The updated rules. `Palantir.Gaze()` is marked `unsafe`, and a safe caller tries to use it.

**Expect:** `CS9362: 'Palantir.Gaze()' must be used in an unsafe context because it is marked as 'unsafe'`

**Say:** "Looking into a Palantir is dangerous. The obligation to audit flows to whoever calls it."

### `01 - Requires unsafe - 01 - caller.cs`

**Shows:** The call wrapped in `unsafe { }`. The app also prints the module attribute the compiler emitted.

**Output:**

```text
The Palantir shows 1 lidless Eye
[module: [System.Runtime.CompilerServices.MemorySafetyRulesAttribute((Int32)2)]]
```

### `01 - Requires unsafe - 02 - body - error.cs` (does not compile)

**Shows:** The inner `unsafe { }` block removed from `Gaze()`.

**Expect:** `CS9360: This operation may only be used in an unsafe context`

**Say:** "Big mental shift: under the new rules, `unsafe` on a method is a *contract for callers*, not a blanket for the method body."

### `02 - unsafe expression - 00.cs`

**Shows:** `public static readonly int Signature = unsafe(ReadSignature());`, an `unsafe` context for a single expression in a field initializer, where an `unsafe` block isn't allowed.

**Output:** `Palantir signature: 0x1234`

## Q&A prep

- **Mixing old and new assemblies?** A new-rules caller treats old-rules members with pointer types in their signature as requires-unsafe. An old-rules caller can't see the new markers.
- **Is there a stable switch?** A future `MemorySafetyRules` MSBuild property is planned, but isn't implemented yet.
