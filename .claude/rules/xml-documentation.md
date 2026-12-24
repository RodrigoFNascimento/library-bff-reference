---
paths:
  - "**/*.cs"
---

# XML documentation in C#

## General rules

- Write all XML documentation comments in English, including descriptions of types, members,
  parameters, return values, exceptions, and remarks.
- Document every `public` or `internal` type and member declared in the application code.
  This includes methods, properties, fields, events, operators, delegates, and interface
  members. Constructors that only receive dependencies do not need documentation.
- A member does not need to repeat the documentation when it inherits suitable documentation from a
  base class or interface. Do not add `<inheritdoc />` when the documentation is already inherited
  automatically, as in interface implementations or members of abstract classes; in those
  cases, leave the member without an XML comment. Use `<inheritdoc />` only when automatic
  inheritance does not provide the documentation or when it is explicitly necessary to expose or
  clarify the inherited contract.
- Do not create comments for implicitly generated members or for behavior provided
  exclusively by the framework, with no code typed by the developer. This includes, for
  example, compiler-synthesized members, source-generated code, or binding
  conventions. Document the explicit configuration that controls this behavior when it is
  `public` or `internal`.
- `private` members do not require XML documentation by default. Document them only when the
  behavior is not obvious and the explanation helps maintain the code.
- The documentation must describe the observable contract: purpose, rules, side effects,
  preconditions, result, and relevant exceptions. Do not merely repeat the member name or the
  implementation.

## `summary` format

- Start the summary with a specific verb that describes the purpose of the type or member. Avoid generic
  formulas, such as "Represents...", when they add no information. Choose the verb according to the role
  of the type: for example, "Models" for domain concepts, "Defines" for enumerations, and "Contains" or
  "Groups" for responses and DTOs. Do not apply these options mechanically; describe the observable
  content and contract precisely.
- Always use the three-line multiline format for `<summary>`, even for short descriptions:

```csharp
/// <summary>
/// Description here.
/// </summary>
```

- Never use a single-line `<summary>` (`/// <summary>Description</summary>`).
- Write the description on the middle line; long descriptions can continue on new `///` lines.
- Keep documentation lines short to make them easier to read in the IDE and in web
  repositories. Prefer approximately 100 characters per line; when the description is longer, continue
  on the next line using the `///` prefix. Do not break XML tags or separate references or
  expressions that should be read as a unit.

## Tags and references

- Use `<param>` for each declared parameter and describe its meaning, accepted values, and
  relevant constraints.
- Use `<typeparam>` for each generic parameter when the type is not self-explanatory.
- Use `<returns>` for methods that return a value; explain the meaning of the result and the relevant
  cases. Do not use the tag for `void` methods.
- Use `<exception cref="...">` for exceptions that are part of the contract or that the consumer
  must handle; do not list accidental exceptions from internal details.
- Use `<remarks>` to complement the summary with rules, limitations, side effects,
  integration, or usage examples that do not fit in the `<summary>`.
- Prefer semantic references, such as `<see cref="TypeOrMember"/>`,
  `<see cref="TypeOrMember">text</see>`, and `<typeparamref name="T"/>`, over repeating names
  without formatting. Use `<see href="...">text</see>` only for relevant external links.
- Make sure `cref`, `name`, and other attributes point to existing symbols or parameters;
  the documentation must not introduce build warnings.

## Examples

For a public method with parameters, a return value, and an exception:

```csharp
/// <summary>
/// Converts a text representation into a <see cref="SemanticVersion"/>.
/// </summary>
/// <param name="value">The text representation of the version.</param>
/// <returns>The converted version.</returns>
/// <exception cref="FormatException">
/// Thrown when the value does not have a valid format.
/// </exception>
public static SemanticVersion Parse(string value)
```

Do not add `<inheritdoc />` to an implementation when the contract documentation is already inherited automatically:

```csharp
public Task Handle(TRequest request, CancellationToken cancellationToken)
```

Use `<inheritdoc />` only when it is necessary to request the inheritance of the documentation or make it explicit:

```csharp
/// <inheritdoc />
public Task Handle(TRequest request, CancellationToken cancellationToken)
```
