# Regular expressions

Use `[GeneratedRegex]` when the pattern is known at compile time. .NET generates the implementation ahead of time, avoids building a `Regex` on each use, and reports pattern errors at compile time.

```csharp
[GeneratedRegex(@"^[0-9]{4}$", RegexOptions.CultureInvariant)]
private static partial Regex PinRegex();
```

The class must also be `partial`. There are real examples in [`SemanticVersion`](../src/Application/Models/Client/SemanticVersion.cs) and in [`LibraryAppUserAgentParser`](../src/Infrastructure/Services/LibraryAppUserAgentParser.cs).

- Use `CultureInvariant` when the match does not depend on culture.
- Limit repetitions, as in `[0-9]{1,8}`, if the input comes from outside.
- Prefer `[0-9]` to `\d`, which also accepts digits from other alphabets.

If the pattern depends on runtime data, use `Regex` with a finite timeout and `Regex.Escape` on the literal parts.
