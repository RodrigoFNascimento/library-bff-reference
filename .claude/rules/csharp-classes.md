---
paths:
  - "**/*.cs"
---

# Building DTOs and entities in C#

These rules apply to DTOs in every layer, regardless of file name or location, and to Domain entities and value objects. They do not apply to services, behaviors, repositories, endpoints, or configuration types; for configuration, follow [`configuration.md`](configuration.md).

## Record or class

- Prefer `record` for DTOs and other data-oriented types when value semantics are appropriate. Use `class` when reference identity, lifecycle, mutation, inheritance, or framework requirements make those semantics unsuitable.
- Records compare properties according to each type's equality: collections usually use reference equality. `with` produces a shallow copy. Do not assume deep equality or immutability; avoid using mutable records as dictionary keys or set elements.
- The `ToString()` generated for records may include property values. Do not expose sensitive data in logs or messages; choosing `class` does not replace protection against structured logging either.

## Positional and nominal records

- Prefer a positional record for small, cohesive messages when all parameters are naturally provided at construction and the call remains clear. Use named arguments when they help avoid swapped values.
- When a positional record declaration gets long, put the parameters on separate lines, one per line, to make it easier to read.
- Prefer a nominal record with properties when there are many fields, optional values, or extensive attributes, or when a named initializer is clearer. Do not apply a hard limit on the number of properties; weigh readability and serialization compatibility.
- When converting between these forms, check constructor calls, deconstructions, attributes, and serialization. Preserve JSON names and the behavior for present, absent, and null fields; the new form must not introduce `required` or defaults that change the contract without evidence.
- The absence of the downstream OpenAPI document prevents you from assuming new presence or nullability requirements, but it does not prevent an independent refactoring that preserves existing behavior. Verify that preservation with tests and report the decisions that still depend on the contract.

## Identifiers

- Use `string` as the default for opaque identifiers in new internal and HTTP contracts: preserve the received value, including leading zeros and alphanumeric characters, without numeric conversion.
- Numeric classification, status, or error codes can remain numeric when that is their meaning. Naming alone does not determine whether a field is an opaque identifier.
- In integration DTOs, respect the type in the downstream contract and translate at the boundary when necessary. Converting a number to text does not recover zeros already lost or widen the formats accepted by the source.
- Do not make incompatible changes to existing contracts without evaluating consumers, integrations, and versioning. Determine presence and nullability from the contract; do not invent an identifier when the source does not provide one.

## Presence, nullability, and default values

- In HTTP contracts, required presence and allowing `null` are independent decisions. For downstream models, follow the dependency's OpenAPI document; for this API's contract, follow the published contract and the operation's rules. Do not infer requirements that are missing from the documentation: confirm them before changing behavior.
- A required field must be present even when `false`, `0`, or another default value is valid. A required, non-nullable field must be present and cannot contain `null`. In this BFF's HTTP responses, `null` values are always omitted from the JSON; therefore, a field that must always be present in the response cannot produce `null`.
- Represent optional input fields or downstream response fields as nullable so that absence is not confused with `string.Empty`, `0`, `false`, or an empty collection. If the downstream contract allows omission but forbids an explicit `null`, use presence validation or another suitable mechanism when the two cases must be distinguished: a nullable property alone usually does not distinguish them.
- In endpoint response DTOs, apply `[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]` to each nullable property. The value remains nullable in the model, but the property does not appear in the JSON when it is `null`; non-null values are still serialized. This rule applies to the BFF's HTTP responses and does not automatically change input or downstream contracts. Confirm that the generated OpenAPI document still represents the field's presence and nullability correctly.
- In endpoint requests and responses, document every field whose presence is required in the `required` list of the OpenAPI schema, including properties of nested objects. For nominal DTOs, use the C# `required` modifier on required properties; in positional records, keep the required constructor parameters and confirm the generated schema. Do not mark a field that can be omitted as required. Use `[Required]` for validation when applicable, not as an automatic substitute for the modifier.
- Do not use default values in HTTP contracts to mask absence. Use a default only when the contract defines that absence is equivalent to that value. Make sure required response fields have a non-null value.
- In internal DTOs, a property does not need an explicit assignment when its default value is valid and deliberately represents the desired state, for example, `false`. For data that the caller must provide, use constructor parameters or `required` when compatible with the flow. Use `string.Empty` or `[]` only when they are valid values with a defined meaning, not just to suppress warnings.
- `required` demands assignment in normal C# construction, and `System.Text.Json` may demand the property's presence; by itself, it does not validate content, `null`, or invariants. Positional parameters, non-nullable types, and `[Required]` do not individually guarantee every presence and nullability rule in every flow either. Check the serializer options in effect and the validation used in the project, and apply the mechanisms appropriate to the boundary.
- When implementing or changing contracts, test absent values, `null`, valid defaults, and relevant invalid values; confirm the payload and the OpenAPI document. Preserve compatibility and explicit failure handling. Do not make an existing contract more restrictive without evaluating the impact on consumers or integrations.

## `init` vs `set`

- Use `init` instead of `set` on properties that will not change after the object is constructed (e.g., DTOs).
- Keep `set` only on properties that must be mutated after initialization.

## Records with `JsonPropertyName`

- In record parameters with `[property: JsonPropertyName(...)]`, put the attribute on one line and the type and name on the next.
- Separate each parameter with a blank line.

```csharp
public sealed record Example(
    [property: JsonPropertyName("amount")]
    decimal? Amount,

    [property: JsonPropertyName("fineId")]
    string FineId);
```
