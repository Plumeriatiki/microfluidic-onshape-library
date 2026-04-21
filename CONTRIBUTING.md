# Contributing to the Microfluidic Onshape Library

Thanks for considering a contribution. This library grows through community use, and additions of new primitives, fabrication methods, and improvements are warmly welcome.

## What contributions are most useful

- **New primitives** — additional microfluidic geometries (T-junctions, herringbone mixers, droplet trap arrays, gradient generators, etc.)
- **New fabrication methods** — design constraints and conventions for fabrication paths beyond those currently documented (PDMS soft lithography, two-photon lithography, wax printing, etc.)
- **Documentation improvements** — clearer explanations, more examples, additional references
- **Bug reports** — primitives that produce incorrect geometry, fail to compile in current Onshape versions, or have parameter validation issues
- **Real-world fabrication results** — photos or data from chips actually made with these primitives. Especially valuable for documenting failure modes.

## Before you start

- Open an issue describing what you want to contribute. This avoids parallel work and lets others weigh in on the approach before you invest time.
- For new primitives, briefly describe the geometry and the fabrication method it's intended for.
- For new fabrication methods, briefly describe the workflow and why existing methods don't cover the use case.

## Conventions for primitives

All primitives should follow the conventions in [`docs/design-conventions.md`](docs/design-conventions.md). Key points:

- Flow direction is +X when there's a primary flow axis
- Channels extrude UP from the substrate (raised features for embossing/casting; cut into substrate for machining methods)
- Length parameters in meters internally; dialog-display units typically µm or mm
- Validation throws `regenError` with explicit field names for any parameter combination that produces invalid geometry
- Header comment block documents the intended fabrication workflow and any references that informed the design
- File versions are explicit (`primitive_v0.1.fs`, `v0.2.fs`, etc.) with changelog in the header

## How to contribute a primitive

1. Develop the primitive in your own Onshape document, iterating until compiles cleanly and produces correct geometry
2. Verify physical correctness (the geometry should be fabricable; sanity-check flow physics if applicable)
3. Add documentation in `docs/primitives/<your-primitive-name>.md` following the format used by existing primitive docs
4. Update the README's primitives list with a one-line description
5. If your primitive informs new design patterns, propose updates to the relevant skill file in `skills/`
6. Submit a pull request

## How to contribute a fabrication method

1. Populate the corresponding `docs/fabrication-methods/<method>.md` and `skills/microfluidic-fab-<method>.md` files (use existing files as templates)
2. Document at minimum: the workflow, minimum feature sizes, recommended channel dimensions, port handling, draft requirements, and material/chemical compatibilities
3. Ideally provide at least one example primitive designed for the new method
4. Submit a pull request

## Development methodology

This library was built using LLM-assisted FeatureScript development. We don't require contributors to use this methodology, but it works well — see [`docs/llm-assisted-development.md`](docs/llm-assisted-development.md) if you want to try it.

## Code of conduct

Be kind, be specific, give credit. The microfluidics community is small enough that everyone benefits from a constructive collaborative norm.

## Questions?

Open a discussion or issue on GitHub. For specific questions about the Impossible Fibers / Astera Institute connection, see the acknowledgments in the README.
