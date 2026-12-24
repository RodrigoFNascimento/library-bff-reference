---
paths:
  - "src/**/Settings/**/*.cs"
  - "src/WebApi/appsettings*.json"
  - "src/Infrastructure/Services/FeatureFlags.cs"
---
# Configuration Instructions

- Declare all configuration types as classes, not as records.
- Use class properties compatible with the default .NET options binding mechanism.
- Preserve runtime configuration validation for properties marked with `[Required]`.
- Add `[ValidateObjectMembers]` to nested configuration properties when recursive validation is needed.

## Adding a required setting

The BFF does not start without a required setting. When adding, renaming, or moving one, update every place that applies:

- `src/WebApi/appsettings.json`: the setting, with an empty value when it is a secret or depends on the environment.
- `src/WebApi/appsettings.Development.json`: the local value, never a secret.
- .NET user secrets: the local value of a secret. Add the command to the Run section of `README.md`.
- `tests/WebApi.Tests.Integration/LibraryBffFixture.cs`: secrets and simulated API addresses, so that the tests do not depend on the machine.
- `compose.yaml`: secrets, which the containers cannot read from the user secrets, and values that differ in containers. Add the variables of the secrets to `README.md`.
- `tools/AppHost/AppHost.cs`: values that differ when running with Aspire. Secrets are not needed, because the BFF reads the user secrets.

## Adding a feature flag

Unlike a required setting, a missing flag does not prevent the BFF from starting: the feature is silently disabled. When adding, renaming, or removing one, update:

- `src/Infrastructure/Services/FeatureFlags.cs`: the name.
- `src/WebApi/appsettings.json`: the default value, in `FeatureManagement`.
- `docs/security.md`: the effect when disabled, in the flag table.
