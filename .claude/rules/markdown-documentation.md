---
paths:
  - "**/*.md"
---

# Markdown documentation instructions

## Required language

- Write all Markdown documentation (`.md`) in English.
- This includes titles, subtitles, paragraphs, lists, tables, notes, warnings, comments in examples, and image alt text.
- Third-party skills in `.claude/skills/` that are kept as in the original source must keep their original content and names to preserve provenance and compatibility.
- Preserve the original form of API names, classes, methods, properties, commands, variables, namespaces, URLs, identifiers, and technical terms that are code or proper names.

## File names

- Name Markdown documentation files in English.
- Preserve conventional names required by tools or skills, such as `CONTRIBUTING.md`, `GLOSSARY.md`, `PULL_REQUEST_TEMPLATE.md`, `CLAUDE.md`, and `SKILL.md`.
- For third-party skills in `.claude/skills/` kept as in the original source, preserve the canonical file and directory names.
- Use lowercase file names, with words separated by hyphens (`kebab-case`) and without accents or special characters.

## Goal and audience

- Before writing, identify the target audience and the result the person should achieve by reading the document.
- Keep each document focused on one main goal.
- Remove information that does not help the reader achieve that goal, or move it to an appropriate section.
- Use direct, professional, inclusive, and unambiguous language.
- Explain acronyms at first use, unless they are universally known in the context of the project.
- Write acronyms in uppercase in documentation text, for example, API, PIN, JWT, and SSO; preserve the spelling of identifiers and code snippets.

## Documentation type

Choose the format best suited to the goal, following the Diátaxis organization:

- **Tutorial:** guides a beginner through a step-by-step learning experience.
- **How-to guide:** solves a specific task or problem for someone who already knows the context.
- **Reference:** describes APIs, settings, parameters, contracts, and behaviors precisely.
- **Explanation:** presents the context, decisions, concepts, limitations, and reasons behind a solution.

Do not mix these types excessively. If a document must serve different goals, split it into smaller documents and connect them with links.

## Recommended structure

- Start with a clear, specific title.
- Add a short summary explaining the purpose of the document.
- Include a prerequisites section when there are dependencies on environment, permissions, tools, or prior knowledge.
- Organize the content with hierarchical headings: `#` for the main title, `##` for sections, and `###` for subsections.
- Use headings that describe the content or the action, avoiding generic ones such as "Miscellaneous" or "Information".
- For long documents, include a table of contents with internal links.
- End with validation, troubleshooting, references, or next steps when relevant.

## Writing style

- Prefer short sentences, active voice, and imperative verbs in procedures.
- Use the same terminology for the same concept throughout the document.
- Avoid redundancy, generic introductions, and explanations that merely repeat the code.
- Separate instructions into numbered steps when order matters.
- Use unordered lists for items with no required sequence.
- Give preference to concrete, runnable examples.
- Explicitly state assumptions, side effects, limitations, and error behaviors.
- Do not use emojis in technical documentation, unless the project standard requires it.

## Code, commands, and examples

- Use code fences with the correct language identifier, such as `csharp`, `json`, `powershell`, `bash`, or `http`.
- Keep examples small, complete enough to be understood, and consistent with the real code.
- Explain the purpose of the example before or after the block; do not put essential explanations only in comments inside the code.
- Use explicit placeholders for sensitive or environment-specific values, such as `<your-key>`, `<environment-name>`, and `<api-url>`.
- Never include real secrets, tokens, passwords, private certificates, or personal data.
- Distinguish commands run by the user from the output produced by the tool.
- Check that commands, file names, paths, options, and examples are still valid before publishing the documentation.

## Links, images, and tables

- Use relative links to other repository files whenever possible.
- Write descriptive link text; avoid generic text such as "click here".
- Check that link targets exist and that fragments point to valid headings.
- Use descriptive alt text for images and do not rely only on visual elements to convey information.
- Use tables only when a tabular comparison improves understanding. For sequential or detailed content, prefer lists or subsections.
- Keep tables simple, with clear headers and concise cells.

## Markdown formatting

- Use standard Markdown compatible with the renderer adopted by the repository.
- Separate headings, paragraphs, lists, and code blocks with blank lines.
- Use a single bullet style within the same document, preferably `-`.
- Use backticks for file names, commands, symbols, values, and short code snippets.
- Use bold to highlight important concepts, not to decorate the text.
- Do not use HTML when Markdown meets the need.
- Avoid excessively long lines, except in URLs, tables, or passages that would lose meaning if wrapped.
- Preserve the UTF-8 encoding and the line endings already used by the repository.

## Security and maintenance

- Do not document real credentials or encourage insecure practices.
- Warn when an instruction requires elevated privileges, changes data, or affects shared environments.
- Prefer idempotent procedures and explain how to undo changes when possible.
- Include the .NET, tool, or API version when it is relevant to the validity of the guidance.
- Update the documentation when you change the behavior described in the code.
- Remove obsolete instructions, broken links, and examples that do not compile or cannot be run.

## Review checklist

Before finishing any `.md` file, confirm:

- [ ] All narrative text is in English.
- [ ] The goal and audience of the document are clear.
- [ ] The chosen documentation type suits the content.
- [ ] The headings follow a logical hierarchy.
- [ ] The steps are in the correct order and can be followed without unnecessary inferences.
- [ ] The examples contain no secrets and use correct syntax.
- [ ] The links, images, and references were checked.
- [ ] The Markdown formatting was rendered or reviewed visually.
- [ ] The content matches the current behavior of the code and settings.
- [ ] There is no duplicate, contradictory, or obsolete information.
