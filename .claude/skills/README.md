# Workspace skills

This index presents the repository's skills, their origin, and their license. Claude Code discovers them through the `SKILL.md` in each directory and loads them when they are relevant to the task; to call one directly, use `/skill-name`.

Repository-specific instructions, such as those for Markdown and XML documentation, govern the files in this project; use third-party skills as a complement compatible with those instructions and the session's.

## Architecture

- [clean-architecture](clean-architecture/SKILL.md) — Use for decisions about layers, dependency direction, boundaries, and isolation of business rules. [Source](https://www.skills.sh/wondelai/skills/clean-architecture)

## Engineering practices

- [clean-code](clean-code/SKILL.md) — Use to evaluate or improve readability and responsibilities when that is the goal of the task. [Source](https://www.skills.sh/wondelai/skills/clean-code)
- [pragmatic-programmer](pragmatic-programmer/SKILL.md) — Use to evaluate engineering practices and design alternatives when that is the goal of the task. [Source](https://www.skills.sh/wondelai/skills/pragmatic-programmer)
- [reduce-cognitive-complexity](reduce-cognitive-complexity/SKILL.md) — Use on demand to investigate a cognitive complexity warning in C# or to evaluate and refactor a requested method. The repository's own skill.

## Downstream integrations

- [implement-downstream-integration](implement-downstream-integration/SKILL.md) — Use to implement selected operations of an HTTP repository from OpenAPI or Swagger, without creating use cases or endpoints. The repository's own skill.

## Documentation

- [domain-modeling](domain-modeling/SKILL.md) — Use for domain concepts and terminology, the glossary, and architectural decisions. [Source](https://www.skills.sh/mattpocock/skills/domain-modeling)
- [documentation-writer](documentation-writer/SKILL.md) — Use to create technical documentation guided by the Diátaxis framework. [Source](https://www.skills.sh/github/awesome-copilot/documentation-writer)
- [csharp-docs](csharp-docs/SKILL.md) — Use as a complementary reference for XML documentation; follow the [repository's XML instructions](../rules/xml-documentation.md). [Source](https://www.skills.sh/github/awesome-copilot/csharp-docs)

## Licenses

Third-party skills are distributed under the MIT license. The texts are in [`licenses`](licenses):

- [wondelai/skills](licenses/wondelai-skills.txt): `clean-architecture`, `clean-code`, and `pragmatic-programmer`.
- [github/awesome-copilot](licenses/github-awesome-copilot.txt): `csharp-docs` and `documentation-writer`.
- [mattpocock/skills](licenses/mattpocock-skills.txt): `domain-modeling`.

The [`skills-lock.json`](../../skills-lock.json) file records the origin of each one.

When adding or removing a skill, update this index and preserve the provenance and metadata of third-party skills.
