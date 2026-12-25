# Workspace skills

This index presents the repository's skills, their origin, and their license. Claude Code discovers them through the `SKILL.md` in each directory and loads them when they are relevant to the task; to call one directly, use `/skill-name`.

Repository-specific instructions, such as those for Markdown and XML documentation, govern the files in this project; use third-party skills as a complement compatible with those instructions and the session's.

## Operations and integrations

- [add-operation](add-operation/SKILL.md) — Use to add or change an operation across the layers, from the domain rule to the endpoint, the tests, and the documentation. The repository's own skill.
- [implement-downstream-integration](implement-downstream-integration/SKILL.md) — Use to implement selected operations of an HTTP repository from OpenAPI or Swagger, without creating use cases or endpoints. The repository's own skill.

## Engineering practices

- [reduce-cognitive-complexity](reduce-cognitive-complexity/SKILL.md) — Use on demand to investigate a cognitive complexity warning in C# or to evaluate and refactor a requested method. The repository's own skill.

## Documentation

- [domain-modeling](domain-modeling/SKILL.md) — Use for domain concepts and terminology, the glossary, and architectural decisions. [Source](https://www.skills.sh/mattpocock/skills/domain-modeling)

## Licenses

Third-party skills are distributed under the MIT license. The texts are in [`licenses`](licenses):

- [mattpocock/skills](licenses/mattpocock-skills.txt): `domain-modeling`.

The [`skills-lock.json`](../../skills-lock.json) file records the origin of each third-party skill.

Before adding a third-party skill, check that it does not repeat or contradict `CLAUDE.md`, the rules, or the guides. When adding or removing a skill, update this index and preserve the provenance and metadata of third-party skills.
