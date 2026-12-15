# 14 - System.Text.Json improvements (.NET 11, bonus)

> PascalCase, naming policies and ignore rules on types, JSON Lines, and serialization for C# 15 unions and closed hierarchies.

## The feature in one minute

- **`JsonNamingPolicy.PascalCase`** joins CamelCase, snake_case and kebab-case.
- **`[JsonNamingPolicy(...)]`** on a class, struct, interface, property or field. Precedence: `[JsonPropertyName]` > member-level policy > type-level policy > `JsonSerializerOptions.PropertyNamingPolicy` > the C# name.
- **`[JsonIgnore(Condition = ...)]` on a type** sets the default ignore condition for its members.
- **JSON Lines:** `JsonSerializer.SerializeAsyncEnumerable(stream, items, topLevelValues: true)` writes one compact JSON value per line (to a `Stream` or a `PipeWriter`), streaming each entry.
- **C# unions:** serialized as the active case, with no wrapper and no `$type`. Deserialization picks the case by JSON token kind, or by property names with `JsonUnionTypeStructuralClassifier`.
- **Closed hierarchies:** `[JsonPolymorphic(InferClosedTypePolymorphism = true)]` infers the derived types and `$type` discriminators, so there's no `[JsonDerivedType]` list to maintain.
- Also new (not demoed): `GetTypeInfo<T>()`/`TryGetTypeInfo<T>()`, open-generic converters, `IReadOnlySet<T>`, `Decimal32/64/128` and `BFloat16` converters, `Utf8JsonWriter.Reset(...)` with new options, F# unions.

**Note:** every step sets `#:property PublishAot=false`. File-based apps publish with Native AOT by default, which disables reflection-based serialization at run time and floods the build with trimming warnings. In real AOT apps, use the source generator instead.

## Links

- What's new in .NET 11 libraries: [System.Text.Json improvements](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/libraries#systemtextjson-improvements)
- Docs: [Serialize union types](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/union-types), [Infer polymorphism from a closed hierarchy](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/polymorphism#infer-polymorphism-from-a-closed-hierarchy), [Apply a naming policy to a type or member](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/customize-properties#apply-a-naming-policy-to-a-type-or-member), [Ignore properties based on a type-level condition](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/ignore-properties#ignore-properties-based-on-a-type-level-condition)

## Time and depth

| Depth | Steps | Time |
| --- | --- | --- |
| Short | `00-01`, `02-00` | ~3 min |
| Full | Everything | ~5 min |

## Steps

### `00 - Naming - 00 - PascalCase.cs`

**Output:**

```text
{"ringBearer":"Frodo","destination":"Mount Doom","secondBreakfast":true}
{"RingBearer":"Frodo","Destination":"Mount Doom","SecondBreakfast":true}
{"ring_bearer":"Frodo","destination":"Mount Doom","second_breakfast":true}
```

### `00 - Naming - 01 - attributes.cs`

**Shows:** A type-level snake_case policy, a member-level kebab-case policy, `[JsonPropertyName("ETA")]`, and a type-level `WhenWritingNull` ignore condition (so `Companion` disappears). Even with `PropertyNamingPolicy = PascalCase` in the options, the attributes win.

**Output (both lines):** `{"ring-bearer":"Frodo","destination":"Mount Doom","ETA":185}`

### `01 - JSON Lines - 00.cs`

**Shows:** The same `IAsyncEnumerable<Member>` written as a JSON array, then as JSON Lines (`topLevelValues: true`), each line appearing as it's produced.

**Output:**

```text
JSON array:
[{"Name":"Frodo","Age":50},{"Name":"Sam","Age":38},{"Name":"Merry","Age":36},{"Name":"Pippin","Age":28}]
JSON Lines:
{"Name":"Frodo","Age":50}
{"Name":"Sam","Age":38}
{"Name":"Merry","Age":36}
{"Name":"Pippin","Age":28}
```

### `02 - Unions - 00.cs`

**Shows:** `union Age(int, string)` round-trips as plain JSON values. `union Steed(Horse, Eagle)` uses `JsonUnionTypeStructuralClassifier` to pick `Eagle` from the `Wingspan` property.

**Output:**

```text
[50,111,"Eldest"]
     Age[3]
╭───┬──────────╮
│ # │ Value    │
├───┼──────────┤
│ 0 │ 50       │
│ 1 │ 111      │
│ 2 │ "Eldest" │
╰───┴──────────╯

               Steed
╭───────┬──────────────────────────╮
│ Name  │ Value                    │
├───────┼──────────────────────────┤
│ Value │          Eagle           │
│       │ ╭──────────┬───────────╮ │
│       │ │ Name     │ Value     │ │
│       │ ├──────────┼───────────┤ │
│       │ │ Name     │ "Gwaihir" │ │
│       │ │ Wingspan │ 12        │ │
│       │ ╰──────────┴───────────╯ │
╰───────┴──────────────────────────╯
```

**Point at:** the JSON has no wrapper and no `$type`, yet the `Steed` came back holding an `Eagle`, picked by its `Wingspan` property.

### `03 - Closed hierarchies - 00.cs`

**Shows:** `[JsonPolymorphic(InferClosedTypePolymorphism = true)] closed record Realm`, with no `[JsonDerivedType]` attributes.

**Output:**

```text
[{"$type":"Shire"},{"$type":"Gondor","Steward":"Denethor"},{"$type":"Mordor"}]
╭───┬──────────────────────────╮
│ # │ Realm[3]                 │
├───┼──────────────────────────┤
│ 0 │      Shire               │
│   │ ╭──────────────╮         │
│   │ │ [No members] │         │
│   │ ╰──────────────╯         │
│ 1 │          Gondor          │
│   │ ╭─────────┬────────────╮ │
│   │ │ Name    │ Value      │ │
│   │ ├─────────┼────────────┤ │
│   │ │ Steward │ "Denethor" │ │
│   │ ╰─────────┴────────────╯ │
│ 2 │      Mordor              │
│   │ ╭──────────────╮         │
│   │ │ [No members] │         │
│   │ ╰──────────────╯         │
╰───┴──────────────────────────╯
```

**Point at:** the type names above each element. A `Realm[]` came back as a `Shire`, a `Gondor` and a `Mordor`.
