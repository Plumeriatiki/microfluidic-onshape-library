# LLM-Assisted FeatureScript Development for Microfluidic CAD

This document describes the methodology used to build the primitives in this library, in which a large language model writes FeatureScript code in a tight iteration loop with the Onshape compiler. The methodology is independently useful for anyone building Onshape custom features, and we document it here both for reproducibility and because it represents a meaningful efficiency gain in domain-specific CAD tooling development.

## The core observation

FeatureScript is a typed, strict language with a large standard library and many domain-specific conventions. Even with strong general programming knowledge, writing correct FeatureScript from scratch typically requires substantial reading of Onshape's documentation, trial-and-error against the compiler, and iteration to achieve clean parametric features.

Modern LLMs have FeatureScript in their training data and can write plausible code, but they make consistent errors: they hallucinate API functions that don't exist, misuse unit syntax, conflate `newSketch` with `newSketchOnPlane`, get bounds spec defaults wrong. Naïvely asking an LLM "write me a custom feature" produces code that compiles only intermittently.

What works well is a tight iteration loop with explicit error feedback:

1. The LLM writes FeatureScript based on a natural-language description
2. The user pastes it into an Onshape Feature Studio and clicks Commit
3. The Onshape compiler reports errors, with line numbers and specific messages
4. The user shares the error output back to the LLM (a screenshot is fine — modern LLMs read screenshots well)
5. The LLM diagnoses the specific error and ships the next version
6. Repeat until the code compiles and produces correct geometry

Convergence to a working primitive typically takes 4–8 iterations — meaningfully faster than from-scratch human development, especially for primitives with non-trivial parametric structure.

## Why this works

Several factors make this loop effective:

- **The Onshape compiler is fast and informative.** Error messages name the function and line that failed. The LLM can read these and target a specific fix.
- **FeatureScript errors are usually local.** Most errors affect one function or one expression, so fixes are scoped.
- **Visual verification is fast.** Once the code compiles, the user adds the feature to a Part Studio and immediately sees whether the geometry is correct. A screenshot back to the LLM closes the loop on geometric correctness.
- **The LLM accumulates context within the conversation.** Each iteration informs the next; gotchas discovered in one round don't recur.

## When this methodology helps and when it doesn't

**Good fit:**
- Building parametric custom features for repetitive geometry patterns
- Domain-specific primitive libraries (microfluidics, mechanical fixtures, architectural elements)
- Translating physical/biological requirements into CAD geometry, where natural-language description of intent is more accessible than direct CAD operations
- Researchers and engineers who understand the physical problem but lack deep FeatureScript expertise

**Poor fit:**
- One-off CAD work that won't be reused or modified
- Highly aesthetic design work where artistic judgment matters more than parametric correctness
- Work that requires interactive sketch-and-modify rather than parametric definition

## How to do this yourself

### Setup

1. Use a capable modern LLM with the ability to read images. We've used Anthropic's Claude (specifically Opus 4.7 in our development); other capable models with vision should work similarly.
2. Open an Onshape document with both a Feature Studio tab and a Part Studio tab. The Feature Studio is where FeatureScript code lives; the Part Studio is where you test the resulting custom features.
3. Download the relevant skill files from this library's [`skills/`](../skills/) directory and attach them to your conversation. These prime the model with FeatureScript syntax patterns and microfluidic design conventions, dramatically reducing initial-iteration errors.

### The iteration loop

For each new primitive:

**Round 1: Description and first draft.**
Describe in natural language what you want. Include physical/biological context where relevant — why this geometry, what constraints matter, what the fabrication target is. The LLM will produce a first draft of the FeatureScript and ask clarifying questions about ambiguous design choices.

**Round 2: First compile.**
Paste the draft into your Feature Studio. Click Commit. Errors appear in the FeatureScript notices panel. Screenshot the errors and send back. The LLM diagnoses and ships v0.2.

**Rounds 3–N: Convergence.**
Each iteration usually fixes a specific category of error: a non-existent API function replaced with one that exists, a unit syntax corrected, a bounds spec restructured. Eventually the code compiles cleanly.

**Visual validation.**
Once the code compiles, add the feature to a Part Studio with default parameters. Press F to fit-view (microfluidic features are small — they often look like a speck at default zoom). Take a screenshot of the geometry and send back. The LLM verifies whether the geometry matches intent.

**Geometric refinement.**
Often the first compiled version has a layout bug — wrong proportions, missing features, misoriented components. Iterate on these the same way: screenshot, describe what's wrong, get a fix.

**Stopping criterion.**
The primitive is done when:
1. It compiles cleanly
2. The geometry visually matches intent at default parameters
3. Key parameters have been varied to verify correct parametric behavior
4. You've thought about whether to ship now or polish further. Default to ship — physical fabrication will reveal more about what needs to change than further on-screen iteration.

### Discipline that helps

- **Bump version numbers in filenames** for every iteration (`primitive_v0.1.fs`, `v0.2.fs`, etc.). Makes it easy to revert and to refer back to specific versions.
- **Update header comments** with what changed each version. This is your changelog and also helps the LLM track context across iterations.
- **Don't bundle changes.** Each iteration should fix the specific reported error or implement a specific requested change. Bundling makes debugging harder.
- **Trust the compiler over the LLM.** When the LLM says "this should work" but the compiler says it doesn't, the compiler is right.
- **Look at the actual error message.** "I'm getting an error" doesn't help; "line 287, qParallelPlanes is not a function" does.
- **Verify visually, not just by compilation.** Code that compiles can produce wrong geometry. Always check the rendered result.

## The skill files

The [`skills/`](../skills/) directory contains markdown documents designed to be loaded into LLM conversations. Each skill captures lessons learned from using this methodology to build the existing library:

- `microfluidic-design-onshape-base.md` — universal FeatureScript and Onshape patterns. Always load this when designing.
- `microfluidic-fab-flexdym.md` — Flexdym + Formlabs hot embossing workflow specifics.
- `microfluidic-fab-machined-slides.md` — CNC machining specifics.
- `microfluidic-fab-glass-capillary.md` — pulled glass capillary fixturing specifics.

These files are the institutional memory of the project. They document not just what works but specifically what *doesn't* work — the FeatureScript identifiers that look like they should exist but don't, the syntax patterns that fail, the design pitfalls that aren't obvious until you've made them. As the library grows, these files should grow with it; new primitives that surface new gotchas should result in updates to the relevant skill.

This pattern — domain skills as durable knowledge captured from LLM-assisted development — generalizes beyond this library and beyond microfluidics. The same approach could be applied to any domain-specific CAD tooling, any code-generation context where the LLM needs both general programming ability and specific domain knowledge.

## Limitations and honest caveats

- **The LLM can be confidently wrong.** Especially about API specifics. The compile-test loop is not optional — it's what catches the wrong things.
- **Iteration count varies.** Simple primitives may converge in 2–3 rounds; complex ones (e.g., the hyperbolic spinning device) may take 8–10 including geometric refinement.
- **Visual verification matters.** Code that compiles can still produce geometrically wrong output. The screenshot-back-to-LLM step is genuinely useful and shouldn't be skipped.
- **The skills are based on what we've actually built.** They cover the design space we've explored. Novel primitive types may surface gotchas not yet documented; when they do, update the skills.
- **This methodology requires a model with good FeatureScript knowledge and good vision capability.** As of this writing (April 2026), Claude Opus 4.7 works well; other capable models likely also do.

## On reproducibility

We've intentionally documented this methodology because it's novel enough that it merits documentation, and because we want others to be able to extend the library without retracing our learning curve. If you build a new primitive using this approach, consider contributing back: the primitive itself, any updates to the skill files based on what you learned, and any documentation improvements that would have helped you when you started.

## Related work

The use of LLMs for code generation in technical and CAD contexts is a rapidly developing area. Notable parallel efforts include:
- The Onshape FeatureScript MCP server work (community projects on GitHub)
- Adam AI Tools for Onshape (cleanup-oriented, not generative)
- General-purpose AI coding assistants (Cursor, Copilot, Claude Code) applied to FeatureScript

What we believe is novel about the approach documented here:
- The explicit iteration loop with the FS compiler as ground truth
- The use of domain-specific "skill" files to bootstrap LLM context
- Application to a specific domain (microfluidics) where physical correctness matters as much as code correctness
- Dual-purpose documentation (skills serve both LLMs and human readers)

We're not aware of these elements being combined in published work as of April 2026. If you know of related efforts, we'd welcome being pointed to them.
