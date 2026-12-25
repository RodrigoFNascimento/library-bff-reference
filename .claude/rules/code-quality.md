---
paths:
  - "**/*.cs"
---

# Code quality and performance

- When a type declaration with an implemented interface gets long, put the inheritance or interface list on the line after the declaration to make it easier to read.
- When constructing a `DateTime`, explicitly provide the appropriate `DateTimeKind`, including `Unspecified` when the source does not specify a time zone. Do not assign UTC or local time without evidence; preserve the existing semantics. Name the numeric arguments, such as `year`, `month`, and `day`, and prefer one argument per line.
- In C# methods, directly return an expression used only in the `return` instead of assigning it to an intermediate variable. Keep the variable when it is needed to preserve the type, evaluation order, resource disposal, or clarity.
- Prefer the concrete return type in private or internal methods when the implementation already produces it and callers do not need an abstraction. This avoids unnecessary interface calls and may enable optimizations such as inlining.
- In indexable collections (`IReadOnlyList<T>`, `IList<T>`, and arrays), prefer direct access through `Count`/`Length`
  and an index over the equivalent `Enumerable` methods, avoiding unnecessary work and allocations. Access `[0]` directly
  only when the collection is guaranteed not to be empty; if the first item is optional, preserve the semantics
  with a `Count`/`Length` check and an appropriate null or default value. For predicate searches, preserve
  order and short-circuiting; use LINQ when the sequence is not indexable or when the operation cannot be
  expressed directly without changing the semantics. Do not materialize a sequence just to replace LINQ with an index.
- When producing a collection from a sequence, prefer a collection expression directly, such as
  `IReadOnlyList<Item> items = [.. sequence.Select(Map)];`, over `ToArray()` or `ToList()` when the target type
  allows it. IDE0305 indicates that chained materialization can be simplified; check the concrete type and the
  semantics before replacing it, because an expression with an interface target type may use another implementation.
  Declare the target type when necessary and keep explicit materialization when the behavior requires it.
- In generic method calls, omit explicit type arguments when the compiler can infer them without changing the overload or the behavior. For example, in `IsAuthenticated().Returns(_ => throw new InvalidOperationException())`, the `bool` return type of `IsAuthenticated()` allows the type of `Returns` to be inferred. Keep them when they are needed to resolve the call or select the intended overload.
- When creating or changing C# files, do not leave unnecessary `using` directives; `dotnet format` reports them as `IDE0005`, including those already covered by global or implicit usings.
- In type aliases and `using` directives, omit `global::` when the qualified name resolves unambiguously; use it only when needed to disambiguate the global namespace.
- Preserve abstract types in port and API contracts when they define a boundary between layers.
