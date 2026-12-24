---
name: reduce-cognitive-complexity
description: "Use on demand to investigate a cognitive complexity warning in C#, or when the user asks to evaluate or refactor a complex method. Identifies the sources of complexity, preserves behavior, and verifies the result when the analyzer is available."
---

# Reduce cognitive complexity in C#

Use this skill when the user presents a cognitive complexity diagnostic or explicitly asks to evaluate or refactor a method. Do not run it automatically on every code change.

## Identify the diagnostic and the scope

1. Read the complete method, its callers, contracts, and relevant tests. Identify the current version of the code before changing anything.
2. Check the message, rule, score, limit, and secondary locations when available. Do not infer that the signature line is the only source of the complexity.
3. Use the limit stated in the diagnostic or by the user. If no limit is available, use 15 as a reference for the manual evaluation and state that choice; do not present it as confirmed analyzer configuration.
4. Restrict the analysis to the requested method and the methods created or changed by the refactoring. Do not fix earlier warnings outside the scope.

## Understand the score

When there is a detailed diagnostic, use the contributions provided by the analyzer. Otherwise, make a manual estimate and identify the contributions with their lines, weights, and sum. As a reference for C#, consider:

- Each initial `if`, `for`, `foreach`, `while`, or `do` loop, `switch`, `switch` expression, `catch`, and ternary operator adds one point plus the nesting level. An `else`, including the one in `else if`, adds one point; the `if` in that `else if` does not receive another independent score.
- `goto` adds one point plus the nesting level. Lambda expressions and non-static local functions increase the nesting level of the structures in their bodies. A static local function is evaluated separately.
- Sequences of `&&` or `||` add one point per sequence of the same operator; operator changes start another sequence. The logical patterns `and` and `or` follow a similar count. For example, `a && b && c || d` adds two points for the logical operators, in addition to any point for the `if` that contains the expression.
- The implementation records one point for direct recursion identified in the method. Ordinary calls, `return`, `??`, and `?.` do not add points on their own. Duplication can make maintenance harder but does not add points directly.

This is a reference for manual analysis, not an executable implementation or a guarantee of equivalence with any version or configuration of the analyzer. In ambiguous cases, especially recursion, local functions, and complex expressions, consult the documentation of the analyzer in use and state the uncertainty; do not present an estimate as the tool's result.

## Refactor and validate

If the user asks only for analysis, report the findings without changing the code. When refactoring is in scope:

1. Identify the parts that contribute most to the score and choose the change that also improves understanding. Consider guard clauses, reduced nesting, and extraction of cohesive responsibilities; do not extract methods just to shift points or reach a number.
2. Preserve execution order, short-circuiting, side effects, cancellation, results, exceptions, and contracts. Do not suppress the diagnostic or change the limit to hide the problem.
3. Run the build and the relevant tests, as described in [Testing](../../../docs/testing.md). Read the actual results and report failures, tests not run, or blockers; investigate and fix regressions caused by the change. If you change unit tests, also follow the repository's Stryker guidance.
4. Reevaluate the original method and the extracted or changed methods. When the same analyzer and configuration are available, run the analysis again and check the diagnostic. Otherwise, present the new score as an estimate and state that the disappearance of the warning was not confirmed.
5. Report the limit used, the relevant contributions, the result before and after, what was actually verified, and any limitations. If it is not safe to reduce the complexity without changing behavior, explain the obstacle instead of claiming success.

## References

The sources below describe the cognitive complexity metric and its implementation in C#. Consult them to confirm details of the manual analysis, especially in ambiguous cases; they are technical references and do not indicate which tools the repository uses.

- [Metric definition](https://docs.sonarsource.com/sonarqube-server/user-guide/code-metrics/metrics-definition/).
- [C# implementation](https://github.com/SonarSource/sonar-dotnet/blob/ac00b4c90eefa0f6d283eb5abd97b35e724e0b43/analyzers/src/SonarAnalyzer.CSharp/Metrics/CSharpCognitiveComplexityMetric.cs).
- [C# rule](https://github.com/SonarSource/sonar-dotnet/blob/ac00b4c90eefa0f6d283eb5abd97b35e724e0b43/analyzers/src/SonarAnalyzer.CSharp/Rules/CognitiveComplexity.cs).
