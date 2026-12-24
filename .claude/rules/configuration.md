---
paths:
  - "src/**/Settings/**/*.cs"
---
# Configuration Instructions

- Declare all configuration types as classes, not as records.
- Use class properties compatible with the default .NET options binding mechanism.
- Preserve runtime configuration validation for properties marked with `[Required]`.
- Add `[ValidateObjectMembers]` to nested configuration properties when recursive validation is needed.
